# -*- coding: utf-8 -*-
"""
استخراج الجداول المفيدة من قاعدة بيانات Access الموجودة في المجلد
(quran/QuranDataset - ToDrHegazi.accdb) إلى ملفات JSON داخل data/sources.

يحتاج مكتبة access-parser:
    pip install access-parser
يكفي تشغيله مرة واحدة فقط؛ بعد ذلك يعتمد build_data.py على ملفات JSON.
"""
import json, os, sys
from access_parser import AccessParser

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "abjad-app", "data", "sources")
DB = os.path.join(ROOT, "quran", "QuranDataset - ToDrHegazi.accdb")


def clean(v):
    if v is None:
        return None
    if isinstance(v, float) and v.is_integer():
        return int(v)
    if isinstance(v, str):
        v = v.replace("\r", " ").replace("\n", " ").strip()
        v = " ".join(v.split())
        return v or None
    return v


def main():
    db = AccessParser(DB)
    w = db.parse_table("tblQuranWord")
    rows = []
    for i in range(len(w["SuraID"])):
        rows.append([clean(w[k][i]) for k in
                     ("PartID", "SuraID", "VerseID", "WordID", "WordRoot", "QuranWord", "WordPronounce", "MeaningEnglish")])
    with open(os.path.join(OUT, "dataset_words.json"), "w", encoding="utf-8") as f:
        json.dump({"columns": ["juz", "sura", "aya", "word", "root", "text", "translit", "meaning_en"], "rows": rows},
                  f, ensure_ascii=False)
    t = db.parse_table("tblQuranTranslation")
    rows = []
    for i in range(len(t["SuraID"])):
        rows.append([clean(t[k][i]) for k in ("PartID", "SuraID", "VerseID", "SaheehInternationalEnglish", "SajdaPlace")])
    with open(os.path.join(OUT, "dataset_translation.json"), "w", encoding="utf-8") as f:
        json.dump({"columns": ["juz", "sura", "aya", "saheeh_en", "sajda"], "rows": rows}, f, ensure_ascii=False)
    print("done", file=sys.stderr)


if __name__ == "__main__":
    main()
