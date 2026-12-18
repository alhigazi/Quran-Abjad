# -*- coding: utf-8 -*-
"""
أداة سطرية لحساب الجُمّل (لا تحتاج أي مكتبات إضافية).

أمثلة:
  python3 abjad.py value "محمد"                 قيمة نص حر
  python3 abjad.py verse 2:255                   قيمة آية (مع تفصيل الكلمات)
  python3 abjad.py sura 36                       مجموع سورة
  python3 abjad.py total                         مجموع القرآن والأجزاء
  python3 abjad.py export abjad.sqlite           تصدير قاعدة SQLite كاملة (حروف/كلمات/آيات/سور/أجزاء)
خيارات عامة:
  --preset user|mashriqi|maghribi   والإعدادات الفردية مثل --madda one --ta_marbuta ta --shadda double
"""
import argparse, json, os, sqlite3, sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from abjad_core import Abjad, load_config  # noqa: E402

DATA = os.path.join(HERE, "app", "data")


def load_js(name):
    with open(os.path.join(DATA, name), encoding="utf-8") as f:
        s = f.read()
    return json.loads(s[s.index("=") + 1:].rstrip().rstrip(";"))


class Quran:
    def __init__(self, ab):
        q = load_js("quran.js")
        self.meta, self.text = q["meta"], q["text"]
        self.ab = ab
        self.wordinfo = load_js("words.js")
        self.refs = []
        for s in self.meta["suras"]:
            for a in range(1, s["ayas"] + 1):
                self.refs.append((s["n"], a))

        def ranges(marks):
            starts = [self.index(s, a) for s, a in marks]
            out, k = [], 0
            for i in range(len(self.text)):
                while k + 1 < len(starts) and i >= starts[k + 1]:
                    k += 1
                out.append(k + 1)
            return out
        self.juz = ranges(self.meta["juz"])
        self.quarter = ranges(self.meta["quarters"])
        self.page = ranges(self.meta["pages"])

    def index(self, s, a):
        return self.meta["suras"][s - 1]["start"] + a - 1

    def words(self, i):
        w = self.text[i].split(" ")
        if self.ab.s["basmala"] == "include" and self.meta["verseBasmala"][i]:
            return self.meta["basmala"].split(" ") + w
        return w

    def info(self, i):
        w = self.wordinfo[i]
        if self.ab.s["basmala"] == "include" and self.meta["verseBasmala"][i]:
            return self.wordinfo[0] + w
        return w

    def verse_value(self, i):
        return sum(self.ab.value(w) for w in self.words(i))


def main():
    cfg = load_config()
    p = argparse.ArgumentParser(description="حساب الجُمّل للقرآن الكريم")
    p.add_argument("cmd", choices=["value", "verse", "sura", "total", "export"])
    p.add_argument("arg", nargs="?")
    p.add_argument("--preset", default=cfg["default_preset"], choices=list(cfg["presets"]))
    p.add_argument("--system", choices=list(cfg["systems"]))
    for k, o in cfg["options"].items():
        p.add_argument("--" + k, choices=list(o["choices"]))
    a = p.parse_args()
    over = {k: getattr(a, k) for k in ["system"] + list(cfg["options"])}
    ab = Abjad(cfg, a.preset, **over)

    if a.cmd == "value":
        ls = ab.letters(a.arg or "")
        print(" + ".join("%s(%d)" % x for x in ls), "=", sum(v for _, v in ls))
        return
    q = Quran(ab)
    if a.cmd == "verse":
        s, v = map(int, a.arg.split(":"))
        i = q.index(s, v)
        for w, inf in zip(q.words(i), q.info(i)):
            print("%-20s %8d   %s" % (w, ab.value(w), (inf[0] if inf else "")))
        print("المجموع:", q.verse_value(i))
    elif a.cmd == "sura":
        n = int(a.arg)
        s = q.meta["suras"][n - 1]
        print(s["name"], sum(q.verse_value(s["start"] + k) for k in range(s["ayas"])))
    elif a.cmd == "total":
        vals = [q.verse_value(i) for i in range(len(q.text))]
        juz = [0] * 31
        for i, v in enumerate(vals):
            juz[q.juz[i]] += v
        for j in range(1, 31):
            print("الجزء %2d: %d" % (j, juz[j]))
        print("المجموع الكلي:", sum(vals))
    elif a.cmd == "export":
        export(q, ab, a.arg or os.path.join(HERE, "abjad.sqlite"))


def export(q, ab, path):
    if os.path.exists(path):
        os.remove(path)
    db = sqlite3.connect(path)
    c = db.cursor()
    c.executescript("""
    CREATE TABLE settings(key TEXT, value TEXT);
    CREATE TABLE letter_values(letter TEXT PRIMARY KEY, value INTEGER);
    CREATE TABLE suras(sura INTEGER PRIMARY KEY, name TEXT, tname TEXT, ename TEXT, type TEXT, revelation_order INTEGER, ayas INTEGER, abjad INTEGER, letters INTEGER, words INTEGER);
    CREATE TABLE verses(id INTEGER PRIMARY KEY, sura INTEGER, aya INTEGER, juz INTEGER, hizb INTEGER, quarter INTEGER, page INTEGER, text TEXT, abjad INTEGER, letters INTEGER, words INTEGER);
    CREATE TABLE words(verse_id INTEGER, sura INTEGER, aya INTEGER, word_no INTEGER, text TEXT, abjad INTEGER, letters INTEGER, root TEXT, translit TEXT, meaning_en TEXT);
    CREATE TABLE letters(verse_id INTEGER, sura INTEGER, aya INTEGER, word_no INTEGER, letter_no INTEGER, letter TEXT, abjad INTEGER);
    CREATE TABLE juz(juz INTEGER PRIMARY KEY, abjad INTEGER, verses INTEGER);
    """)
    c.executemany("INSERT INTO settings VALUES(?,?)", list(ab.s.items()))
    c.executemany("INSERT INTO letter_values VALUES(?,?)", list(ab.table.items()))
    sura_tot = {}
    juz_tot = {}
    for i in range(len(q.text)):
        s, a = q.refs[i]
        ws, inf = q.words(i), q.info(i)
        vt = lt = 0
        for k, w in enumerate(ws):
            ls = ab.letters(w)
            val = sum(v for _, v in ls)
            vt += val
            lt += len(ls)
            x = inf[k] if k < len(inf) and inf[k] else ["", "", ""]
            c.execute("INSERT INTO words VALUES(?,?,?,?,?,?,?,?,?,?)", (i + 1, s, a, k + 1, w, val, len(ls), x[0], x[1], x[2]))
            c.executemany("INSERT INTO letters VALUES(?,?,?,?,?,?,?)",
                          [(i + 1, s, a, k + 1, n + 1, ch, v) for n, (ch, v) in enumerate(ls)])
        c.execute("INSERT INTO verses VALUES(?,?,?,?,?,?,?,?,?,?,?)",
                  (i + 1, s, a, q.juz[i], (q.quarter[i] + 3) // 4, q.quarter[i], q.page[i], " ".join(ws), vt, lt, len(ws)))
        t = sura_tot.setdefault(s, [0, 0, 0])
        t[0] += vt; t[1] += lt; t[2] += len(ws)
        j = juz_tot.setdefault(q.juz[i], [0, 0])
        j[0] += vt; j[1] += 1
    for su in q.meta["suras"]:
        t = sura_tot[su["n"]]
        c.execute("INSERT INTO suras VALUES(?,?,?,?,?,?,?,?,?,?)",
                  (su["n"], su["name"], su["tname"], su["ename"], su["type"], su["order"], su["ayas"], t[0], t[1], t[2]))
    c.executemany("INSERT INTO juz VALUES(?,?,?)", [(k, v[0], v[1]) for k, v in sorted(juz_tot.items())])
    c.executescript("CREATE INDEX w_abjad ON words(abjad); CREATE INDEX w_root ON words(root); CREATE INDEX v_abjad ON verses(abjad); CREATE INDEX l_letter ON letters(letter);")
    db.commit()
    db.close()
    print("تم التصدير إلى", path)


if __name__ == "__main__":
    main()
