# -*- coding: utf-8 -*-
"""
محرك حساب الجُمّل (مكتبة بايثون قياسية فقط، بلا اعتماديات).
المنطق نفسه مطبّق في app/abjad.js حتى تتطابق النتائج بين التطبيق والأداة السطرية.
"""
import json, os

HERE = os.path.dirname(os.path.abspath(__file__))
CONFIG_PATH = os.path.join(HERE, "config", "abjad.json")

SHADDA = "ّ"
# الحركات والتنوين والسكون والشدة وعلامات المصحف والتطويل: لا قيمة لها
MARKS = set(chr(c) for c in list(range(0x064B, 0x0660)) + [0x0670, 0x0640] + list(range(0x06D6, 0x06EE)))


def load_config(path=CONFIG_PATH):
    with open(path, encoding="utf-8") as f:
        return json.load(f)


def settings_from(config, preset=None, **overrides):
    name = preset or config["default_preset"]
    s = dict(config["presets"][name])
    s.pop("name", None)
    s.update({k: v for k, v in overrides.items() if v is not None})
    return s


def letter_parts(ch, s, table):
    """يُرجع قائمة (الحرف المعتمد، القيمة) لحرف مكتوب واحد حسب الإعدادات."""
    A = table["ا"]
    if ch in ("ا", "أ", "إ", "ٱ"):
        return [("ا", A)]
    if ch == "آ":
        return [("ا", A), ("ا", A)] if s["madda"] == "two" else [("ا", A)]
    if ch == "ء":
        return [("ء", A if s["hamza"] == "alif" else 0)]
    if ch == "ؤ":
        m = s["waw_hamza"]
        if m == "alif":
            return [("ؤ", A)]
        if m == "waw":
            return [("و", table["و"])]
        return [("و", table["و"]), ("ء", A)]
    if ch == "ئ":
        m = s["ya_hamza"]
        if m == "alif":
            return [("ئ", A)]
        if m == "ya":
            return [("ي", table["ي"])]
        return [("ي", table["ي"]), ("ء", A)]
    if ch == "ة":
        return [("ة", table["ه"] if s["ta_marbuta"] == "ha" else table["ت"])]
    if ch == "ى":
        return [("ى", table["ي"] if s["alif_maqsura"] == "ya" else A)]
    if ch in table:
        return [(ch, table[ch])]
    return []


class Abjad:
    def __init__(self, config=None, preset=None, **overrides):
        self.config = config or load_config()
        self.s = settings_from(self.config, preset, **overrides)
        self.table = self.config["systems"][self.s["system"]]["values"]

    def letters(self, text):
        """قائمة (الحرف كما كُتب، القيمة) لكل حرف له قيمة."""
        out = []
        chars = list(text)
        for i, ch in enumerate(chars):
            if ch in MARKS or ch.isspace():
                continue
            parts = letter_parts(ch, self.s, self.table)
            if not parts:
                continue
            val = sum(v for _, v in parts)
            # الشدة تأتي بعد الحرف وقد يفصلها عنه حركة
            doubled = False
            if self.s["shadda"] == "double":
                j = i + 1
                while j < len(chars) and chars[j] in MARKS:
                    if chars[j] == SHADDA:
                        doubled = True
                        break
                    j += 1
            out.append((ch, val))
            if doubled:
                out.append((ch, val))
        return out

    def value(self, text):
        return sum(v for _, v in self.letters(text))


def strip_marks(text):
    return "".join(c for c in text if c not in MARKS)


def normalize(text):
    """تطبيع للبحث: حذف التشكيل وتوحيد صور الألف والهمزة والتاء المربوطة والألف المقصورة."""
    t = strip_marks(text)
    for a, b in (("أ", "ا"), ("إ", "ا"), ("آ", "ا"), ("ٱ", "ا"), ("ى", "ي"), ("ة", "ه"), ("ؤ", "و"), ("ئ", "ي")):
        t = t.replace(a, b)
    return t
