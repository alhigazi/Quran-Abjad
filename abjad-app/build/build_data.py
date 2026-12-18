# -*- coding: utf-8 -*-
"""
يبني ملفات البيانات التي يقرؤها التطبيق (app/data/*.js) من الملفات الموجودة في المجلد:
  - ../quran-simple.txt              نص المصحف (Tanzil Simple) — المصدر المعتمد للحساب
  - data/sources/quran-data.xml      بيانات السور والأجزاء والأحزاب والصفحات (Tanzil)
  - data/sources/muyassar.txt        التفسير الميسّر (Tanzil) — معاني الآيات بالعربية
  - data/sources/dataset_words.json  جذور الكلمات ومعانيها بالإنجليزية (من QuranDataset.accdb)
  - data/sources/dataset_translation.json  ترجمة صحيح انترناشونال (من QuranDataset.accdb)
  - config/abjad.json                جداول الجُمّل والإعدادات

التشغيل:  python3 build/build_data.py
"""
import difflib, json, os, sys, xml.etree.ElementTree as ET

HERE = os.path.dirname(os.path.abspath(__file__))
APP_ROOT = os.path.dirname(HERE)
PROJECT = os.path.dirname(APP_ROOT)
sys.path.insert(0, APP_ROOT)
from abjad_core import normalize, strip_marks  # noqa: E402

SRC = os.path.join(APP_ROOT, "data", "sources")
OUT = os.path.join(APP_ROOT, "app", "data")


def read_quran():
    with open(os.path.join(PROJECT, "quran-simple.txt"), encoding="utf-8") as f:
        lines = [l.strip() for l in f if l.strip() and not l.startswith("#")]
    assert len(lines) == 6236, len(lines)
    return lines


def read_meta():
    root = ET.parse(os.path.join(SRC, "quran-data.xml")).getroot()
    suras = []
    for s in root.find("suras"):
        a = s.attrib
        suras.append({"n": int(a["index"]), "name": a["name"], "tname": a["tname"], "ename": a["ename"],
                      "type": "مكية" if a["type"] == "Meccan" else "مدنية", "order": int(a["order"]),
                      "ayas": int(a["ayas"]), "start": int(a["start"]), "rukus": int(a["rukus"])})

    def marks(tag, group):
        return [[int(e.attrib["sura"]), int(e.attrib["aya"])] for e in root.find(group).findall(tag)]

    sajdas = [[int(e.attrib["sura"]), int(e.attrib["aya"]), e.attrib.get("type", "")]
              for e in root.find("sajdas").findall("sajda")]
    return {"suras": suras, "juz": marks("juz", "juzs"), "quarters": marks("quarter", "hizbs"),
            "pages": marks("page", "pages"), "manzils": marks("manzil", "manzils"), "sajdas": sajdas}


def read_muyassar():
    d = {}
    with open(os.path.join(SRC, "muyassar.txt"), encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("|", 2)
            if len(p) == 3 and p[0].isdigit():
                d[(int(p[0]), int(p[1]))] = p[2].strip()
    return d


def key_norm(w):
    t = normalize(w).replace("ء", "")
    return t.replace("ـ", "")


def align_words(simple_words, ds_words):
    """يربط كلمات نص Tanzil بكلمات قاعدة البيانات (جذر/معنى). يُرجع لكل كلمة فهرسًا أو None."""
    if len(simple_words) == len(ds_words):
        return list(range(len(ds_words))), True
    a = [key_norm(w) for w in simple_words]
    b = [key_norm(w["text"] or "") for w in ds_words]
    res = [None] * len(a)
    sm = difflib.SequenceMatcher(a=a, b=b, autojunk=False)
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == "equal" or (tag == "replace" and i2 - i1 == j2 - j1):
            for k in range(i2 - i1):
                res[i1 + k] = j1 + k
    return res, False


def main():
    config = json.load(open(os.path.join(APP_ROOT, "config", "abjad.json"), encoding="utf-8"))
    lines = read_quran()
    meta = read_meta()
    muyassar = read_muyassar()

    tr = json.load(open(os.path.join(SRC, "dataset_translation.json"), encoding="utf-8"))
    trans = {(r[1], r[2]): r[3] for r in tr["rows"] if r[2] and r[2] > 0}

    ds = json.load(open(os.path.join(SRC, "dataset_words.json"), encoding="utf-8"))
    by_verse = {}
    for r in ds["rows"]:
        juz, s, a, wi, root, text, translit, mean = r
        if not a or a < 1:
            continue  # صفوف البسملة في قاعدة البيانات
        by_verse.setdefault((s, a), []).append({"i": wi, "root": root, "text": text, "tr": translit, "en": mean})
    for v in by_verse.values():
        v.sort(key=lambda x: x["i"])

    basmala = lines[0]
    texts, verse_basmala = [], []
    tafsir, english, words = [], [], []
    stats = {"verses_exact": 0, "verses_aligned": 0, "words": 0, "words_linked": 0}
    idx = 0
    for su in meta["suras"]:
        for a in range(1, su["ayas"] + 1):
            t = lines[idx]
            has_b = False
            if a == 1 and su["n"] not in (1, 9) and t.startswith(basmala + " "):
                t = t[len(basmala) + 1:]
                has_b = True
            texts.append(t)
            verse_basmala.append(1 if has_b else 0)
            tafsir.append(muyassar.get((su["n"], a), ""))
            english.append(trans.get((su["n"], a), ""))
            sw = t.split(" ")
            dw = by_verse.get((su["n"], a), [])
            mapping, exact = align_words(sw, dw) if dw else ([None] * len(sw), False)
            stats["verses_exact" if exact else "verses_aligned"] += 1
            row = []
            for k, m in enumerate(mapping):
                stats["words"] += 1
                if m is None:
                    row.append(0)
                else:
                    d = dw[m]
                    stats["words_linked"] += 1
                    root = (d["root"] or "").replace(" ", "")
                    row.append([root, d["tr"] or "", d["en"] or ""])
            words.append(row)
            idx += 1

    os.makedirs(OUT, exist_ok=True)

    def write_js(name, var, obj):
        with open(os.path.join(OUT, name), "w", encoding="utf-8") as f:
            f.write("window.%s=" % var)
            json.dump(obj, f, ensure_ascii=False, separators=(",", ":"))
            f.write(";\n")

    meta["basmala"] = basmala
    meta["verseBasmala"] = verse_basmala
    write_js("quran.js", "QURAN", {"meta": meta, "text": texts})
    write_js("tafsir.js", "TAFSIR", tafsir)
    write_js("english.js", "ENGLISH", english)
    write_js("words.js", "WORDINFO", words)
    write_js("config.js", "ABJAD_CONFIG", config)
    topics = json.load(open(os.path.join(APP_ROOT, "config", "topics.json"), encoding="utf-8"))
    write_js("topics.js", "PRESET_TOPICS", topics)
    print(json.dumps(stats, ensure_ascii=False))


if __name__ == "__main__":
    main()
