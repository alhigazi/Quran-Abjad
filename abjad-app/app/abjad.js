/* محرك حساب الجُمّل — نفس منطق abjad_core.py */
(function () {
  const SHADDA = 'ّ';
  const MARKS = new Set();
  for (let c = 0x064B; c < 0x0660; c++) MARKS.add(String.fromCharCode(c));
  [0x0670, 0x0640].forEach(c => MARKS.add(String.fromCharCode(c)));
  for (let c = 0x06D6; c < 0x06EE; c++) MARKS.add(String.fromCharCode(c));

  function stripMarks(t) { let o = ''; for (const c of t) if (!MARKS.has(c)) o += c; return o; }
  const NORM = [['أ', 'ا'], ['إ', 'ا'], ['آ', 'ا'], ['ٱ', 'ا'], ['ى', 'ي'], ['ة', 'ه'], ['ؤ', 'و'], ['ئ', 'ي']];
  function normalize(t) { t = stripMarks(t || ''); for (const [a, b] of NORM) t = t.split(a).join(b); return t; }

  function makeEngine(settings, config) {
    const base = config.systems[settings.system].values;
    const table = Object.assign({}, base, settings.overrides || {});
    const A = table['ا'];
    const cache = new Map();
    function parts(ch) {
      if (cache.has(ch)) return cache.get(ch);
      let r = [];
      if (ch === 'ا' || ch === 'أ' || ch === 'إ' || ch === 'ٱ') r = [A];
      else if (ch === 'آ') r = settings.madda === 'two' ? [A, A] : [A];
      else if (ch === 'ء') r = [settings.hamza === 'alif' ? A : 0];
      else if (ch === 'ؤ') r = settings.waw_hamza === 'alif' ? [A] : settings.waw_hamza === 'waw' ? [table['و']] : [table['و'], A];
      else if (ch === 'ئ') r = settings.ya_hamza === 'alif' ? [A] : settings.ya_hamza === 'ya' ? [table['ي']] : [table['ي'], A];
      else if (ch === 'ة') r = [settings.ta_marbuta === 'ha' ? table['ه'] : table['ت']];
      else if (ch === 'ى') r = [settings.alif_maqsura === 'ya' ? table['ي'] : A];
      else if (table[ch] !== undefined) r = [table[ch]];
      const v = r.length ? r.reduce((a, b) => a + b, 0) : null;
      cache.set(ch, v);
      return v;
    }
    const dbl = settings.shadda === 'double';
    /** قائمة [الحرف، القيمة] */
    function letters(text) {
      const out = [];
      const chars = Array.from(text || '');
      for (let i = 0; i < chars.length; i++) {
        const ch = chars[i];
        if (MARKS.has(ch)) continue;
        const v = parts(ch);
        if (v === null) continue;
        out.push([ch, v]);
        if (dbl) {
          for (let j = i + 1; j < chars.length && MARKS.has(chars[j]); j++) {
            if (chars[j] === SHADDA) { out.push([ch, v, 1]); break; }
          }
        }
      }
      return out;
    }
    function value(text) { let s = 0; for (const [, v] of letters(text)) s += v; return s; }
    return { letters, value, table, letterValue: parts };
  }

  window.Abjad = { makeEngine, normalize, stripMarks, MARKS };
})();
