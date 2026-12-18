/* مستكشف القرآن بحساب الجُمّل — الواجهة */
(function () {
  'use strict';
  const { makeEngine, normalize } = window.Abjad;
  const CFG = window.ABJAD_CONFIG;
  const META = QURAN.meta;
  const TEXT = QURAN.text;
  const N = TEXT.length;
  const SURAS = META.suras;
  const BASMALA = META.basmala;

  // ---------- أدوات ----------
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));
  const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  const fmt = n => Number(n).toLocaleString('en-US');
  const digitalRoot = n => n === 0 ? 0 : 1 + ((n - 1) % 9);
  const gcd = (a, b) => { while (b) [a, b] = [b, a % b]; return a; };
  const sumArr = a => { let s = 0; for (const x of a) s += x; return s; };
  function el(html) { const t = document.createElement('template'); t.innerHTML = html.trim(); return t.content.firstElementChild; }

  // ---------- فهارس ثابتة ----------
  const verseSura = new Int16Array(N), verseAya = new Int16Array(N);
  SURAS.forEach(s => { for (let a = 1; a <= s.ayas; a++) { verseSura[s.start + a - 1] = s.n; verseAya[s.start + a - 1] = a; } });
  const vIndex = (s, a) => SURAS[s - 1].start + a - 1;
  function rangeIndex(marks) { // marks: [[sura,aya],...] → رقم القسم لكل آية (يبدأ من 1)
    const out = new Int16Array(N); const starts = marks.map(([s, a]) => vIndex(s, a));
    let k = 0; for (let i = 0; i < N; i++) { while (k + 1 < starts.length && i >= starts[k + 1]) k++; out[i] = k + 1; } return out;
  }
  const juzOf = rangeIndex(META.juz), quarterOf = rangeIndex(META.quarters), pageOf = rangeIndex(META.pages);
  const hizbOf = quarterOf.map(q => Math.ceil(q / 4));
  const ref = i => `${SURAS[verseSura[i] - 1].name} ${verseAya[i]}`;
  const refNum = i => `${verseSura[i]}:${verseAya[i]}`;

  const normVerse = TEXT.map(t => normalize(t));
  let normTafsir = null; const getNormTafsir = () => normTafsir || (normTafsir = TAFSIR.map(t => normalize(t)));
  const verseRoots = WORDINFO.map(ws => { const s = new Set(); ws.forEach(w => { if (w && w[0]) w[0].split('|').forEach(r => r && s.add(r)); }); return s; });

  // ---------- الإعدادات ----------
  const LS = 'abjad-settings-v1';
  function presetSettings(name) { const p = Object.assign({}, CFG.presets[name]); delete p.name; p.preset = name; p.overrides = {}; return p; }
  let settings = (() => { try { const s = JSON.parse(localStorage.getItem(LS)); if (s && s.system) return s; } catch (e) { } return presetSettings(CFG.default_preset); })();
  function saveSettings() { localStorage.setItem(LS, JSON.stringify(settings)); }

  // ---------- الحساب الكامل ----------
  let E, D; // المحرك والبيانات المحسوبة
  function verseWords(i) {
    const w = TEXT[i].split(' ');
    return settings.basmala === 'include' && META.verseBasmala[i] ? BASMALA.split(' ').concat(w) : w;
  }
  function verseWordInfo(i) {
    const w = WORDINFO[i];
    return settings.basmala === 'include' && META.verseBasmala[i] ? WORDINFO[0].concat(w) : w;
  }
  function recompute() {
    E = makeEngine(settings, CFG);
    const wv = new Array(N), vv = new Float64Array(N), vl = new Int32Array(N), vw = new Int32Array(N);
    const letterStats = new Map();
    const uniq = new Map();
    for (let i = 0; i < N; i++) {
      const words = verseWords(i), vals = new Array(words.length);
      let tot = 0, lc = 0;
      for (let k = 0; k < words.length; k++) {
        const ls = E.letters(words[k]); let s = 0;
        for (const [ch, v] of ls) { s += v; let o = letterStats.get(ch); if (!o) letterStats.set(ch, o = { count: 0, sum: 0 }); o.count++; o.sum += v; }
        vals[k] = s; tot += s; lc += ls.length;
        const key = Abjad.stripMarks(words[k]);
        let u = uniq.get(key); if (!u) uniq.set(key, u = { key, text: words[k], value: s, count: 0, occ: [] });
        u.count++; u.occ.push([i, k]);
      }
      wv[i] = vals; vv[i] = tot; vl[i] = lc; vw[i] = words.length;
    }
    const agg = (idx, n) => { const a = new Float64Array(n + 1); for (let i = 0; i < N; i++) a[idx[i]] += vv[i]; return a; };
    D = {
      wv, vv, vl, vw, letterStats, uniq: Array.from(uniq.values()),
      sura: agg(verseSura, 114), juz: agg(juzOf, 30), hizb: agg(hizbOf, 60), page: agg(pageOf, META.pages.length),
      total: sumArr(vv), letters: sumArr(vl), words: sumArr(vw)
    };
    D.uniqByKey = uniq;
    $('#grand').innerHTML = `مجموع جُمّل القرآن: <b>${fmt(D.total)}</b> · ${fmt(D.letters)} حرفًا · ${fmt(D.words)} كلمة · ${fmt(N)} آية <span class="muted">(${esc(currentPresetLabel())})</span>
      <span class="quick"><label><input type="checkbox" id="q-shadda" ${settings.shadda === 'double' ? 'checked' : ''}> الشدة = حرفان</label>
      <label><input type="checkbox" id="q-basmala" ${settings.basmala === 'include' ? 'checked' : ''}> إضافة البسملة</label>
      <select id="q-system">${Object.entries(CFG.systems).map(([k, s]) => `<option value="${k}" ${settings.system === k ? 'selected' : ''}>${esc(s.name.split(' (')[0])}</option>`).join('')}</select></span>`;
    $('#q-shadda').onchange = e => { settings.shadda = e.target.checked ? 'double' : 'single'; saveSettings(); refreshAll(); };
    $('#q-basmala').onchange = e => { settings.basmala = e.target.checked ? 'include' : 'exclude'; saveSettings(); refreshAll(); };
    $('#q-system').onchange = e => { settings.system = e.target.value; settings.overrides = {}; saveSettings(); refreshAll(); };
  }
  function currentPresetLabel() {
    const p = CFG.presets[settings.preset];
    const same = p && Object.keys(p).every(k => k === 'name' || settings[k] === p[k]) && !Object.keys(settings.overrides || {}).length;
    return same ? p.name : 'إعدادات مخصّصة — ' + CFG.systems[settings.system].name.split(' ')[0];
  }

  // ---------- مكوّنات العرض ----------
  function statsOf(v) { return `<span class="tag">الجذر الرقمي ${digitalRoot(v)}</span><span class="tag">باقي ÷7 = ${v % 7}</span><span class="tag">باقي ÷19 = ${v % 19}</span>`; }
  function wordChip(i, k, word, val) {
    const info = verseWordInfo(i)[k];
    const tip = info ? `${info[0] ? 'الجذر: ' + info[0] + ' — ' : ''}${info[2] || ''}` : '';
    return `<span class="wchip" data-v="${i}" data-k="${k}" title="${esc(tip)}"><span class="wt">${esc(word)}</span><span class="wv">${fmt(val)}</span></span>`;
  }
  function verseRow(i, opts = {}) {
    const words = verseWords(i);
    const chips = words.map((w, k) => wordChip(i, k, w, D.wv[i][k])).join(' ');
    return `<div class="verse" data-v="${i}">
      <div class="vhead"><a class="vref" data-v="${i}">${esc(ref(i))}</a><span class="vval">${fmt(D.vv[i])}</span>
      <span class="muted small">${D.vl[i]} حرفًا · ${D.vw[i]} كلمة · ج${juzOf[i]} · ص${pageOf[i]}</span>
      ${opts.extra || ''}<button class="ghost small toggle-meaning" data-v="${i}">المعنى</button></div>
      <div class="vtext">${chips}</div><div class="meaning hidden"></div></div>`;
  }
  function bindVerseList(root) {
    root.addEventListener('click', e => {
      const chip = e.target.closest('.wchip'); if (chip) { showWord(+chip.dataset.v, +chip.dataset.k); return; }
      const r = e.target.closest('.vref'); if (r) { showVerse(+r.dataset.v); return; }
      const t = e.target.closest('.toggle-meaning');
      if (t) { const box = t.closest('.verse').querySelector('.meaning'); const i = +t.dataset.v; box.innerHTML = meaningHtml(i); box.classList.toggle('hidden'); }
      const s = e.target.closest('[data-sura]'); if (s) { openSura(+s.dataset.sura); }
    });
  }
  function meaningHtml(i) {
    return `<div class="tafsir"><b>التفسير الميسّر:</b> ${esc(TAFSIR[i] || '—')}</div><div class="en" dir="ltr">${esc(ENGLISH[i] || '')}</div>`;
  }
  function bars(values, labels, opts = {}) {
    const max = Math.max(...values, 1), n = values.length, W = 900, H = 220, bw = W / n;
    let s = `<svg class="chart" viewBox="0 0 ${W} ${H + 20}" preserveAspectRatio="none">`;
    values.forEach((v, i) => {
      const h = v / max * H;
      s += `<rect x="${W - (i + 1) * bw + 0.5}" y="${H - h}" width="${Math.max(bw - 1, 0.5)}" height="${h}" data-i="${i}" class="${opts.hl && opts.hl(i) ? 'hl' : ''}"><title>${esc(labels[i])}: ${fmt(v)}</title></rect>`;
    });
    return s + `</svg>`;
  }
  function modal(html) {
    const m = $('#modal'); $('#modal-body').innerHTML = html; m.classList.remove('hidden'); $('#modal-body').scrollTop = 0;
    return $('#modal-body');
  }

  // ---------- تفاصيل الآية والكلمة ----------
  function showVerse(i) {
    const info = verseWordInfo(i), words = verseWords(i);
    const rows = words.map((w, k) => {
      const inf = info[k] || 0; const ls = E.letters(w);
      return `<tr><td class="ar big"><a class="wlink" data-v="${i}" data-k="${k}">${esc(w)}</a></td><td><b>${fmt(D.wv[i][k])}</b></td><td>${esc(inf ? inf[0] : '')}</td><td dir="ltr">${esc(inf ? inf[1] : '')}</td><td dir="ltr">${esc(inf ? inf[2] : '')}</td><td class="small">${ls.map(([c, v, d]) => `${esc(c)}${d ? 'ّ' : ''}=${v}`).join(' + ')}</td></tr>`;
    }).join('');
    const same = []; for (let j = 0; j < N; j++) if (j !== i && D.vv[j] === D.vv[i]) same.push(j);
    const body = modal(`<h2>${esc(ref(i))} <span class="muted">(${refNum(i)})</span></h2>
      <div class="bigval">${fmt(D.vv[i])}</div><div>${statsOf(D.vv[i])}<span class="tag">${D.vl[i]} حرفًا</span><span class="tag">${D.vw[i]} كلمة</span><span class="tag">الجزء ${juzOf[i]}</span><span class="tag">الحزب ${hizbOf[i]}</span><span class="tag">الصفحة ${pageOf[i]}</span></div>
      <div class="vtext big">${words.map((w, k) => wordChip(i, k, w, D.wv[i][k])).join(' ')}</div>
      ${meaningHtml(i)}
      <h3>الكلمات</h3><table class="tbl"><tr><th>الكلمة</th><th>الجُمّل</th><th>الجذر</th><th>النطق</th><th>المعنى</th><th>تفصيل الحروف</th></tr>${rows}</table>
      <h3>آيات لها القيمة نفسها (${same.length})</h3><div class="list">${same.slice(0, 200).map(j => `<a class="vref" data-v="${j}">${esc(ref(j))}</a>`).join(' · ') || '—'}</div>
      <p><button class="ghost" data-sura="${verseSura[i]}">فتح السورة</button></p>`);
    body.onclick = e => {
      const w = e.target.closest('.wlink,.wchip'); if (w) return showWord(+w.dataset.v, +w.dataset.k);
      const r = e.target.closest('.vref'); if (r) return showVerse(+r.dataset.v);
      const s = e.target.closest('[data-sura]'); if (s) { closeModal(); openSura(+s.dataset.sura, i); }
    };
  }
  function showWord(i, k) { showWordText(verseWords(i)[k], verseWordInfo(i)[k], [i, k]); }
  function showWordText(word, info, at) {
    const ls = E.letters(word), val = ls.reduce((a, [, v]) => a + v, 0);
    const key = Abjad.stripMarks(word); const u = D.uniqByKey.get(key);
    const sameVal = D.uniq.filter(x => x.value === val && x.key !== key).sort((a, b) => b.count - a.count);
    let rootWords = [];
    const root = info && info[0];
    if (root) {
      const parts = new Set(root.split('|').filter(Boolean)); const seen = new Map();
      for (let j = 0; j < N; j++) { const wi = WORDINFO[j]; if (!wi.some(x => x && x[0] && x[0].split('|').some(r => parts.has(r)))) continue;
        const ws = TEXT[j].split(' '); wi.forEach((x, kk) => { if (x && x[0] && x[0].split('|').some(r => parts.has(r)) && ws[kk]) { const kk2 = Abjad.stripMarks(ws[kk]); const o = seen.get(kk2) || { w: ws[kk], c: 0 }; o.c++; seen.set(kk2, o); } }); }
      rootWords = Array.from(seen.values()).sort((a, b) => b.c - a.c);
    }
    const body = modal(`<h2 class="ar">${esc(word)}</h2><div class="bigval">${fmt(val)}</div><div>${statsOf(val)}<span class="tag">${ls.length} حرفًا</span>${u ? `<span class="tag">تكررت ${u.count} مرة</span>` : ''}</div>
      ${info ? `<p>الجذر: <b>${esc(info[0] || '—')}</b> · النطق: <span dir="ltr">${esc(info[1] || '')}</span> · المعنى: <span dir="ltr">${esc(info[2] || '')}</span></p>` : ''}
      <h3>تفصيل الحروف</h3><div class="letters">${ls.map(([c, v, d]) => `<span class="lchip${d ? ' dbl' : ''}" title="${d ? 'حرف مكرر بسبب الشدة' : ''}"><b>${esc(c)}${d ? 'ّ' : ''}</b><i>${v}</i></span>`).join('')}</div>
      ${at ? `<p>من: <a class="vref" data-v="${at[0]}">${esc(ref(at[0]))}</a></p>` : ''}
      ${u ? `<h3>مواضعها في القرآن (${u.count})</h3><div class="list">${u.occ.slice(0, 300).map(([j]) => `<a class="vref" data-v="${j}">${esc(ref(j))}</a>`).join(' · ')}</div>` : ''}
      ${root ? `<h3>كلمات من الجذر «${esc(root)}» (${rootWords.length})</h3><div class="list">${rootWords.slice(0, 150).map(o => `<a class="wtext">${esc(o.w)}</a><small> (${o.c}) ${fmt(E.value(o.w))}</small>`).join(' · ')}</div>` : ''}
      <h3>كلمات قرآنية لها القيمة نفسها (${sameVal.length})</h3><div class="list">${sameVal.slice(0, 200).map(x => `<a class="wtext">${esc(x.text)}</a><small> (${x.count})</small>`).join(' · ') || '—'}</div>`);
    body.onclick = e => {
      const r = e.target.closest('.vref'); if (r) return showVerse(+r.dataset.v);
      const w = e.target.closest('.wtext'); if (w) { const uu = D.uniqByKey.get(Abjad.stripMarks(w.textContent)); if (uu) showWord(uu.occ[0][0], uu.occ[0][1]); else showWordText(w.textContent, null, null); }
    };
  }
  function closeModal() { $('#modal').classList.add('hidden'); }

  // ---------- تبويب: المصحف ----------
  function initBrowse() {
    const sel = $('#sura-select');
    sel.innerHTML = SURAS.map(s => `<option value="${s.n}">${s.n}. ${esc(s.name)}</option>`).join('');
    $('#juz-select').innerHTML = '<option value="">— أو اختر جزءًا —</option>' + META.juz.map((_, j) => `<option value="${j + 1}">الجزء ${j + 1}</option>`).join('');
    sel.onchange = () => openSura(+sel.value);
    $('#juz-select').onchange = e => { if (e.target.value) openJuz(+e.target.value); };
    bindVerseList($('#browse-list'));
  }
  function openSura(n, focus) {
    switchTab('browse');
    $('#sura-select').value = n; $('#juz-select').value = '';
    const s = SURAS[n - 1], idx = []; for (let a = 0; a < s.ayas; a++) idx.push(s.start + a);
    const letters = sumArr(idx.map(i => D.vl[i])), words = sumArr(idx.map(i => D.vw[i]));
    const rank = Array.from(D.sura).slice(1).filter(v => v > D.sura[n]).length + 1;
    $('#browse-head').innerHTML = `<h2>سورة ${esc(s.name)} <span class="muted small">${esc(s.tname)} — ${esc(s.ename)}</span></h2>
      <div class="bigval">${fmt(D.sura[n])}</div>
      <div>${statsOf(D.sura[n])}<span class="tag">${s.type}</span><span class="tag">ترتيب النزول ${s.order}</span><span class="tag">${s.ayas} آية</span><span class="tag">${fmt(words)} كلمة</span><span class="tag">${fmt(letters)} حرفًا</span><span class="tag">ترتيبها بالقيمة ${rank} من 114</span><span class="tag">${(D.sura[n] / D.total * 100).toFixed(3)}٪ من المجموع</span></div>
      ${settings.basmala === 'exclude' && n !== 1 && n !== 9 ? `<div class="muted small">البسملة (${fmt(E.value(BASMALA))}) غير مضافة — يمكن تغيير ذلك من الإعدادات.</div>` : ''}
      ${bars(idx.map(i => D.vv[i]), idx.map(i => 'آية ' + verseAya[i]))}`;
    $('#browse-list').innerHTML = idx.map(i => verseRow(i)).join('');
    bindChart($('#browse-head svg'), k => scrollToVerse(idx[k]));
    if (focus !== undefined) scrollToVerse(focus); else window.scrollTo(0, 0);
  }
  function openJuz(j) {
    switchTab('browse');
    const idx = []; for (let i = 0; i < N; i++) if (juzOf[i] === j) idx.push(i);
    const suras = [...new Set(idx.map(i => verseSura[i]))];
    $('#browse-head').innerHTML = `<h2>الجزء ${j}</h2><div class="bigval">${fmt(D.juz[j])}</div>
      <div>${statsOf(D.juz[j])}<span class="tag">${idx.length} آية</span><span class="tag">من ${esc(ref(idx[0]))} إلى ${esc(ref(idx[idx.length - 1]))}</span></div>
      <div class="list">${suras.map(s => { const v = sumArr(idx.filter(i => verseSura[i] === s).map(i => D.vv[i])); return `<a data-sura="${s}">${esc(SURAS[s - 1].name)}</a> <small>${fmt(v)}</small>`; }).join(' · ')}</div>
      ${bars(idx.map(i => D.vv[i]), idx.map(i => ref(i)))}`;
    $('#browse-head').onclick = e => { const s = e.target.closest('[data-sura]'); if (s) openSura(+s.dataset.sura); };
    $('#browse-list').innerHTML = idx.map(i => verseRow(i)).join('');
    bindChart($('#browse-head svg'), k => scrollToVerse(idx[k]));
    window.scrollTo(0, 0);
  }
  function scrollToVerse(i) {
    const node = $(`#browse-list .verse[data-v="${i}"]`);
    if (node) { node.scrollIntoView({ block: 'center' }); node.classList.add('flash'); setTimeout(() => node.classList.remove('flash'), 1500); }
  }
  function bindChart(svg, fn) { if (svg) svg.addEventListener('click', e => { const r = e.target.closest('rect'); if (r) fn(+r.dataset.i); }); }

  // ---------- تبويب: الحاسبة ----------
  function runCalc() {
    const text = $('#calc-input').value.trim();
    const out = $('#calc-out');
    if (!text) { out.innerHTML = ''; return; }
    const words = text.split(/\s+/);
    const val = E.value(text);
    const wordRows = words.map(w => `<span class="wchip calcw"><span class="wt">${esc(w)}</span><span class="wv">${fmt(E.value(w))}</span></span>`).join(' ');
    const ls = E.letters(text);
    const sameWords = D.uniq.filter(x => x.value === val).sort((a, b) => b.count - a.count);
    const sameVerses = []; for (let i = 0; i < N; i++) if (D.vv[i] === val) sameVerses.push(i);
    const sameSuras = []; for (let s = 1; s <= 114; s++) if (D.sura[s] === val) sameSuras.push(s);
    const nText = normalize(text);
    const occ = []; if (nText.length > 1) for (let i = 0; i < N && occ.length < 300; i++) if (normVerse[i].includes(nText)) occ.push(i);
    const shNote = settings.shadda === 'double' && !text.includes('\u0651') ? '<div class="muted small">«الشدة = حرفان» مفعّل، لكن النص المكتوب بلا شدة؛ اكتب الشدة (ّ) على الحرف المشدد ليُحسب مرتين.</div>' : '';
    out.innerHTML = `${shNote}<div class="bigval">${fmt(val)}</div><div>${statsOf(val)}<span class="tag">${ls.length} حرفًا</span><span class="tag">${words.length} كلمة</span></div>
      <div class="vtext">${wordRows}</div>
      <h3>تفصيل الحروف</h3><div class="letters">${ls.map(([c, v, d]) => `<span class="lchip${d ? ' dbl' : ''}" title="${d ? 'حرف مكرر بسبب الشدة' : ''}"><b>${esc(c)}${d ? 'ّ' : ''}</b><i>${v}</i></span>`).join('')}</div>
      <h3>ورود النص في القرآن (${occ.length}${occ.length === 300 ? '+' : ''})</h3><div class="list">${occ.map(i => `<a class="vref" data-v="${i}">${esc(ref(i))}</a>`).join(' · ') || '—'}</div>
      <h3>كلمات قرآنية بالقيمة نفسها (${sameWords.length})</h3><div class="list">${sameWords.slice(0, 300).map(x => `<a class="wchip-link" data-v="${x.occ[0][0]}" data-k="${x.occ[0][1]}">${esc(x.text)}</a><small> (${x.count})</small>`).join(' · ') || '—'}</div>
      <h3>آيات بالقيمة نفسها (${sameVerses.length})</h3><div class="list">${sameVerses.slice(0, 300).map(i => `<a class="vref" data-v="${i}">${esc(ref(i))}</a>`).join(' · ') || '—'}</div>
      <h3>سور مجموعها القيمة نفسها (${sameSuras.length})</h3><div class="list">${sameSuras.map(s => `<a data-sura="${s}">${esc(SURAS[s - 1].name)}</a>`).join(' · ') || '—'}</div>`;
  }
  function initCalc() {
    $('#calc-input').addEventListener('input', runCalc);
    $('#calc-out').addEventListener('click', e => {
      const w = e.target.closest('.wchip-link'); if (w) return showWord(+w.dataset.v, +w.dataset.k);
      const r = e.target.closest('.vref'); if (r) return showVerse(+r.dataset.v);
      const s = e.target.closest('[data-sura]'); if (s) openSura(+s.dataset.sura);
    });
  }

  // ---------- تبويب: البحث ----------
  function verseMatches(q) {
    const nq = normalize(q.text || '').trim();
    const roots = (q.text || '').replace(/\s+/g, '').replace(/[ًٌٍَُِّْ]/g, '');
    return i => {
      if (q.from && verseSura[i] < q.from) return false;
      if (q.to && verseSura[i] > q.to) return false;
      if (!nq) return true;
      switch (q.by) {
        case 'text': return normVerse[i].includes(nq);
        case 'word': return (' ' + normVerse[i] + ' ').includes(' ' + nq + ' ');
        case 'root': return verseRoots[i].has(roots) || [...verseRoots[i]].some(r => normalize(r) === normalize(roots));
        case 'meaning': return getNormTafsir()[i].includes(nq) || (ENGLISH[i] || '').toLowerCase().includes((q.text || '').toLowerCase());
      }
      return true;
    };
  }
  function valueOk(q) {
    return v => (q.min === '' || v >= +q.min) && (q.max === '' || v <= +q.max) && (!q.div || v % +q.div === 0) && (!q.droot || digitalRoot(v) === +q.droot);
  }
  function runSearch() {
    const q = {
      text: $('#s-text').value, by: $('#s-by').value, level: $('#s-level').value,
      min: $('#s-min').value, max: $('#s-max').value, div: $('#s-div').value, droot: $('#s-droot').value,
      from: +$('#s-from').value || 0, to: +$('#s-to').value || 0
    };
    if (q.min !== '' && q.max === '' && $('#s-exact').checked) q.max = q.min;
    const vm = verseMatches(q), ok = valueOk(q), out = $('#search-out');
    const nq = normalize(q.text).trim();
    let html = '';
    if (q.level === 'verse') {
      const res = []; for (let i = 0; i < N; i++) if (vm(i) && ok(D.vv[i])) res.push(i);
      html = summary(res.length, sumArr(res.map(i => D.vv[i])), 'آية') + res.slice(0, 400).map(i => verseRow(i)).join('') + more(res.length, 400);
    } else if (q.level === 'word') {
      const roots = q.text.replace(/\s+/g, '');
      const res = [];
      for (const u of D.uniq) {
        if (!ok(u.value)) continue;
        const [i0] = u.occ[0];
        if (q.from && verseSura[i0] < q.from && u.occ.every(([i]) => verseSura[i] < q.from)) continue;
        if (nq) {
          if (q.by === 'text' && !normalize(u.key).includes(nq)) continue;
          if (q.by === 'word' && normalize(u.key) !== nq) continue;
          if (q.by === 'root') { const inf = verseWordInfo(u.occ[0][0])[u.occ[0][1]]; if (!inf || !inf[0].split('|').some(r => normalize(r) === normalize(roots))) continue; }
          if (q.by === 'meaning') { const inf = verseWordInfo(u.occ[0][0])[u.occ[0][1]]; if (!inf || !(inf[2] || '').toLowerCase().includes(q.text.toLowerCase().trim())) continue; }
        }
        let occ = u.occ; if (q.from || q.to) occ = occ.filter(([i]) => (!q.from || verseSura[i] >= q.from) && (!q.to || verseSura[i] <= q.to));
        if (!occ.length) continue;
        res.push({ u, occ });
      }
      res.sort((a, b) => b.occ.length - a.occ.length);
      const totalOcc = sumArr(res.map(r => r.occ.length));
      html = summary(res.length, sumArr(res.map(r => r.u.value * r.occ.length)), 'كلمة مختلفة', `${fmt(totalOcc)} موضع`) +
        `<table class="tbl"><tr><th>الكلمة</th><th>الجُمّل</th><th>التكرار</th><th>الجذر</th><th>المعنى</th><th>أول موضع</th></tr>` +
        res.slice(0, 500).map(({ u, occ }) => { const inf = verseWordInfo(occ[0][0])[occ[0][1]] || 0; return `<tr><td class="ar big"><a class="wchip-link" data-v="${occ[0][0]}" data-k="${occ[0][1]}">${esc(u.text)}</a></td><td><b>${fmt(u.value)}</b></td><td>${occ.length}</td><td>${esc(inf ? inf[0] : '')}</td><td dir="ltr" class="small">${esc(inf ? inf[2] : '')}</td><td><a class="vref" data-v="${occ[0][0]}">${esc(ref(occ[0][0]))}</a></td></tr>`; }).join('') + '</table>' + more(res.length, 500);
    } else {
      const lvl = q.level, count = lvl === 'sura' ? 114 : lvl === 'juz' ? 30 : 60;
      const of = lvl === 'sura' ? verseSura : lvl === 'juz' ? juzOf : hizbOf, arr = D[lvl];
      const hits = new Int32Array(count + 1); for (let i = 0; i < N; i++) if (vm(i)) hits[of[i]]++;
      const res = []; for (let k = 1; k <= count; k++) if (hits[k] && ok(arr[k])) res.push(k);
      const name = k => lvl === 'sura' ? `${k}. سورة ${SURAS[k - 1].name}` : lvl === 'juz' ? `الجزء ${k}` : `الحزب ${k}`;
      html = summary(res.length, sumArr(res.map(k => arr[k])), lvl === 'sura' ? 'سورة' : lvl === 'juz' ? 'جزء' : 'حزب') +
        `<table class="tbl"><tr><th>الاسم</th><th>الجُمّل</th><th>آيات مطابقة للنص</th><th>الجذر الرقمي</th></tr>` +
        res.map(k => `<tr><td>${lvl === 'sura' ? `<a data-sura="${k}">${esc(name(k))}</a>` : lvl === 'juz' ? `<a data-juz="${k}">${esc(name(k))}</a>` : esc(name(k))}</td><td><b>${fmt(arr[k])}</b></td><td>${nq ? hits[k] : '—'}</td><td>${digitalRoot(arr[k])}</td></tr>`).join('') + '</table>';
    }
    out.innerHTML = html;
  }
  const summary = (n, total, unit, extra) => `<div class="summary">النتائج: <b>${fmt(n)}</b> ${unit}${extra ? ' · ' + extra : ''} · مجموع قيمها: <b>${fmt(total)}</b> · ${statsOf(total)}</div>`;
  const more = (n, lim) => n > lim ? `<p class="muted">عُرض أول ${lim} من ${fmt(n)} — ضيّق البحث لعرض البقية، أو صدّر النتائج من تبويب الإعدادات.</p>` : '';
  function initSearch() {
    const opts = '<option value="">—</option>' + SURAS.map(s => `<option value="${s.n}">${s.n}. ${esc(s.name)}</option>`).join('');
    $('#s-from').innerHTML = opts; $('#s-to').innerHTML = opts;
    $('#search-form').addEventListener('submit', e => { e.preventDefault(); runSearch(); });
    const out = $('#search-out'); bindVerseList(out);
    out.addEventListener('click', e => {
      const w = e.target.closest('.wchip-link'); if (w) return showWord(+w.dataset.v, +w.dataset.k);
      const j = e.target.closest('[data-juz]'); if (j) openJuz(+j.dataset.juz);
    });
  }

  // ---------- تبويب: الإحصاءات ----------
  let statSort = { key: 'idx', dir: 1 };
  function runStats() {
    const lvl = $('#st-level').value; const out = $('#stats-out');
    if (lvl === 'letters') return letterStats(out);
    if (lvl === 'values') return valueStats(out);
    const arr = D[lvl], count = arr.length - 1;
    const of = lvl === 'sura' ? verseSura : lvl === 'juz' ? juzOf : lvl === 'hizb' ? hizbOf : pageOf;
    const verses = new Int32Array(count + 1), letters = new Int32Array(count + 1), words = new Int32Array(count + 1);
    for (let i = 0; i < N; i++) { verses[of[i]]++; letters[of[i]] += D.vl[i]; words[of[i]] += D.vw[i]; }
    const name = k => lvl === 'sura' ? `${k}. ${SURAS[k - 1].name}` : lvl === 'juz' ? `الجزء ${k}` : lvl === 'hizb' ? `الحزب ${k}` : `الصفحة ${k}`;
    let rows = []; for (let k = 1; k <= count; k++) rows.push({ idx: k, name: name(k), value: arr[k], verses: verses[k], words: words[k], letters: letters[k], avg: arr[k] / verses[k], dr: digitalRoot(arr[k]) });
    const div = +$('#st-div').value;
    const hl = div ? (k => rows[k].value % div === 0) : null;
    const chart = bars(rows.map(r => r.value), rows.map(r => r.name), { hl });
    rows.sort((a, b) => (a[statSort.key] > b[statSort.key] ? 1 : a[statSort.key] < b[statSort.key] ? -1 : 0) * statSort.dir);
    const values = rows.map(r => r.value);
    const mx = rows.reduce((a, b) => b.value > a.value ? b : a), mn = rows.reduce((a, b) => b.value < a.value ? b : a);
    const divCount = div ? values.filter(v => v % div === 0).length : 0;
    const th = (k, t) => `<th data-k="${k}" class="sortable">${t}${statSort.key === k ? (statSort.dir > 0 ? ' ▲' : ' ▼') : ''}</th>`;
    out.innerHTML = `<div class="summary">المجموع: <b>${fmt(D.total)}</b> · الأعلى: ${esc(mx.name)} (${fmt(mx.value)}) · الأدنى: ${esc(mn.name)} (${fmt(mn.value)}) · المتوسط: ${fmt(Math.round(D.total / count))}
      ${div ? ` · <b>${divCount}</b> من ${count} تقبل القسمة على ${div}` : ''}</div>${chart}
      <table class="tbl"><tr>${th('idx', '#')}${th('name', 'الاسم')}${th('value', 'الجُمّل')}${th('verses', 'الآيات')}${th('words', 'الكلمات')}${th('letters', 'الحروف')}${th('avg', 'متوسط الآية')}${th('dr', 'الجذر الرقمي')}${div ? `<th>÷${div}</th>` : ''}</tr>
      ${rows.map(r => `<tr class="${div && r.value % div === 0 ? 'hlrow' : ''}"><td>${r.idx}</td><td>${lvl === 'sura' ? `<a data-sura="${r.idx}">${esc(r.name)}</a>` : lvl === 'juz' ? `<a data-juz="${r.idx}">${esc(r.name)}</a>` : esc(r.name)}</td><td><b>${fmt(r.value)}</b></td><td>${r.verses}</td><td>${fmt(r.words)}</td><td>${fmt(r.letters)}</td><td>${fmt(Math.round(r.avg))}</td><td>${r.dr}</td>${div ? `<td>${r.value % div === 0 ? '✓' : r.value % div}</td>` : ''}</tr>`).join('')}</table>`;
    bindChart($('svg', out), k => { if (lvl === 'sura') openSura(k + 1); else if (lvl === 'juz') openJuz(k + 1); });
  }
  function letterStats(out) {
    const rows = Array.from(D.letterStats.entries()).map(([c, o]) => ({ c, ...o })).sort((a, b) => b.sum - a.sum);
    const totalCount = sumArr(rows.map(r => r.count));
    out.innerHTML = `<div class="summary">${fmt(totalCount)} حرفًا محسوبًا · مجموعها ${fmt(D.total)}</div>
      ${bars(rows.map(r => r.sum), rows.map(r => r.c))}
      <table class="tbl"><tr><th>الحرف</th><th>القيمة الحالية</th><th>عدد مرات وروده</th><th>نسبته من الحروف</th><th>مساهمته في المجموع</th><th>نسبة المساهمة</th></tr>
      ${rows.map(r => `<tr><td class="ar big">${esc(r.c)}</td><td>${fmt(r.count ? r.sum / r.count : 0)}</td><td>${fmt(r.count)}</td><td>${(r.count / totalCount * 100).toFixed(2)}٪</td><td><b>${fmt(r.sum)}</b></td><td>${(r.sum / D.total * 100).toFixed(2)}٪</td></tr>`).join('')}</table>`;
  }
  function valueStats(out) {
    const counts = new Map(); for (let i = 0; i < N; i++) counts.set(D.vv[i], (counts.get(D.vv[i]) || 0) + 1);
    const rep = Array.from(counts.entries()).filter(([, c]) => c > 1).sort((a, b) => b[1] - a[1]);
    const dr = new Array(10).fill(0); for (let i = 0; i < N; i++) dr[digitalRoot(D.vv[i])]++;
    const wc = D.uniq.slice().sort((a, b) => b.count - a.count).slice(0, 60);
    out.innerHTML = `<h3>توزيع الجذر الرقمي لقيم الآيات</h3>${bars(dr.slice(1), dr.slice(1).map((_, i) => 'الجذر ' + (i + 1)))}
      <div class="list">${dr.slice(1).map((c, i) => `<span class="tag">${i + 1}: ${c} آية</span>`).join('')}</div>
      <h3>قيم تكررت لأكثر من آية (${rep.length})</h3><div class="list">${rep.slice(0, 200).map(([v, c]) => `<a class="valq" data-val="${v}">${fmt(v)}</a><small> (${c})</small>`).join(' · ')}</div>
      <h3>أكثر الكلمات تكرارًا وقيمها</h3><table class="tbl"><tr><th>الكلمة</th><th>التكرار</th><th>الجُمّل</th><th>مجموع مساهمتها</th></tr>${wc.map(u => `<tr><td class="ar big"><a class="wchip-link" data-v="${u.occ[0][0]}" data-k="${u.occ[0][1]}">${esc(u.text)}</a></td><td>${u.count}</td><td>${fmt(u.value)}</td><td>${fmt(u.value * u.count)}</td></tr>`).join('')}</table>`;
  }
  function initStats() {
    $('#st-level').onchange = () => { statSort = { key: 'idx', dir: 1 }; runStats(); };
    $('#st-div').onchange = runStats;
    const out = $('#stats-out');
    out.addEventListener('click', e => {
      const t = e.target.closest('th.sortable'); if (t) { const k = t.dataset.k; statSort = { key: k, dir: statSort.key === k ? -statSort.dir : (k === 'idx' || k === 'name' ? 1 : -1) }; return runStats(); }
      const s = e.target.closest('[data-sura]'); if (s) return openSura(+s.dataset.sura);
      const j = e.target.closest('[data-juz]'); if (j) return openJuz(+j.dataset.juz);
      const w = e.target.closest('.wchip-link'); if (w) return showWord(+w.dataset.v, +w.dataset.k);
      const v = e.target.closest('.valq'); if (v) { switchTab('search'); $('#s-level').value = 'verse'; $('#s-text').value = ''; $('#s-min').value = v.dataset.val; $('#s-max').value = v.dataset.val; runSearch(); }
    });
  }

  // ---------- تبويب: المقارنة ----------
  let cmpItems = [];
  function resolveItem(type, raw) {
    raw = (raw || '').trim();
    if (type === 'sura') { const n = +raw || (SURAS.find(s => normalize(s.name) === normalize(raw.replace(/^سورة\s*/, ''))) || {}).n; if (!n || n < 1 || n > 114) return null; const s = SURAS[n - 1]; const idx = Array.from({ length: s.ayas }, (_, a) => s.start + a); return { name: 'سورة ' + s.name, idx }; }
    if (type === 'juz') { const j = +raw; if (!(j >= 1 && j <= 30)) return null; const idx = []; for (let i = 0; i < N; i++) if (juzOf[i] === j) idx.push(i); return { name: 'الجزء ' + j, idx }; }
    if (type === 'hizb') { const h = +raw; if (!(h >= 1 && h <= 60)) return null; const idx = []; for (let i = 0; i < N; i++) if (hizbOf[i] === h) idx.push(i); return { name: 'الحزب ' + h, idx }; }
    if (type === 'verse') { const m = raw.match(/(\d+)\s*[:：\-\/]\s*(\d+)(?:\s*[-–]\s*(\d+))?/); if (!m) return null; const s = +m[1], a = +m[2], b = m[3] ? +m[3] : a; if (!SURAS[s - 1] || a < 1 || b > SURAS[s - 1].ayas || b < a) return null; const idx = []; for (let x = a; x <= b; x++) idx.push(vIndex(s, x)); return { name: `${SURAS[s - 1].name} ${a}${b !== a ? '–' + b : ''}`, idx }; }
    if (type === 'topic') { const t = allTopics().find(t => t.name === raw); if (!t) return null; return { name: 'موضوع: ' + t.name, idx: topicVerses(t) }; }
    if (type === 'text') { if (!raw) return null; return { name: raw, text: raw }; }
    return null;
  }
  function itemValues(it) {
    if (it.text) { const ls = E.letters(it.text); return { value: ls.reduce((a, [, v]) => a + v, 0), letters: ls.length, words: it.text.split(/\s+/).length, verses: 0 }; }
    return { value: sumArr(it.idx.map(i => D.vv[i])), letters: sumArr(it.idx.map(i => D.vl[i])), words: sumArr(it.idx.map(i => D.vw[i])), verses: it.idx.length };
  }
  function renderCompare() {
    const out = $('#cmp-out');
    if (!cmpItems.length) { out.innerHTML = '<p class="muted">أضف عنصرين أو أكثر للمقارنة.</p>'; return; }
    const rows = cmpItems.map(it => ({ it, ...itemValues(it) }));
    const base = rows[0].value; const g = rows.reduce((a, r) => gcd(a, r.value), 0);
    const total = sumArr(rows.map(r => r.value));
    out.innerHTML = `${bars(rows.map(r => r.value), rows.map(r => r.it.name))}
      <table class="tbl"><tr><th>العنصر</th><th>الجُمّل</th><th>الحروف</th><th>الكلمات</th><th>الآيات</th><th>الفرق عن الأول</th><th>النسبة إلى الأول</th><th>الجذر الرقمي</th><th>÷7</th><th>÷19</th><th></th></tr>
      ${rows.map((r, k) => `<tr><td>${esc(r.it.name)}</td><td><b>${fmt(r.value)}</b></td><td>${fmt(r.letters)}</td><td>${fmt(r.words)}</td><td>${r.verses || '—'}</td><td>${k ? fmt(r.value - base) : '—'}</td><td>${k && base ? (r.value / base).toFixed(4) : '—'}</td><td>${digitalRoot(r.value)}</td><td>${r.value % 7}</td><td>${r.value % 19}</td><td><button class="ghost small" data-rm="${k}">حذف</button></td></tr>`).join('')}</table>
      <div class="summary">مجموع العناصر: <b>${fmt(total)}</b> · القاسم المشترك الأكبر: <b>${fmt(g)}</b>${rows.length === 2 ? ` · الفرق المطلق: <b>${fmt(Math.abs(rows[0].value - rows[1].value))}</b>` : ''}${rows.every(r => r.value === base) ? ' · <b>القيم متساوية</b>' : ''}</div>`;
  }
  function initCompare() {
    const typeSel = $('#cmp-type');
    const hint = { sura: 'رقم السورة أو اسمها، مثل 36 أو يس', verse: 'مثل 2:255 أو 1:1-7', juz: 'رقم الجزء 1–30', hizb: 'رقم الحزب 1–60', topic: 'اسم موضوع من تبويب المواضيع', text: 'أي كلمة أو عبارة' };
    typeSel.onchange = () => { $('#cmp-input').placeholder = hint[typeSel.value]; const dl = $('#cmp-dl'); dl.innerHTML = typeSel.value === 'topic' ? allTopics().map(t => `<option value="${esc(t.name)}">`).join('') : typeSel.value === 'sura' ? SURAS.map(s => `<option value="${esc(s.name)}">`).join('') : ''; };
    typeSel.onchange();
    $('#cmp-form').addEventListener('submit', e => {
      e.preventDefault(); const it = resolveItem(typeSel.value, $('#cmp-input').value);
      if (!it) { $('#cmp-err').textContent = 'لم أتعرّف على المدخل — ' + hint[typeSel.value]; return; }
      $('#cmp-err').textContent = ''; cmpItems.push(it); $('#cmp-input').value = ''; renderCompare();
    });
    $('#cmp-clear').onclick = () => { cmpItems = []; renderCompare(); };
    $('#cmp-out').addEventListener('click', e => { const b = e.target.closest('[data-rm]'); if (b) { cmpItems.splice(+b.dataset.rm, 1); renderCompare(); } });
    renderCompare();
  }

  // ---------- تبويب: المواضيع ----------
  const LT = 'abjad-topics-v1';
  const userTopics = () => { try { return JSON.parse(localStorage.getItem(LT)) || []; } catch (e) { return []; } };
  const allTopics = () => PRESET_TOPICS.topics.map(t => ({ ...t, preset: true })).concat(userTopics());
  const topicCache = new Map();
  function topicVerses(t) {
    const key = JSON.stringify([t.roots, t.terms, t.meaning]); if (topicCache.has(key)) return topicCache.get(key);
    const roots = (t.roots || []).map(normalize), terms = (t.terms || []).map(normalize).filter(Boolean);
    const mterms = (t.meaning || []).map(normalize).filter(Boolean), nt = mterms.length ? getNormTafsir() : null;
    const res = [];
    for (let i = 0; i < N; i++) {
      let hit = false;
      if (roots.length) for (const r of verseRoots[i]) if (roots.includes(normalize(r))) { hit = true; break; }
      if (!hit && terms.length) hit = terms.some(x => normVerse[i].includes(x));
      if (!hit && mterms.length) hit = mterms.some(x => nt[i].includes(x));
      if (hit) res.push(i);
    }
    topicCache.set(key, res); return res;
  }
  function renderTopicList() {
    const ts = allTopics();
    $('#topic-list').innerHTML = ts.map((t, k) => { const vs = topicVerses(t); return `<li><a data-t="${k}">${esc(t.name)}</a> <small>${vs.length} آية · ${fmt(sumArr(vs.map(i => D.vv[i])))}</small>${t.preset ? '' : ` <button class="ghost small" data-del="${esc(t.name)}">حذف</button>`}</li>`; }).join('');
  }
  function openTopic(k) {
    const t = allTopics()[k]; const vs = topicVerses(t); const total = sumArr(vs.map(i => D.vv[i]));
    const per = new Float64Array(115), cnt = new Int32Array(115); vs.forEach(i => { per[verseSura[i]] += D.vv[i]; cnt[verseSura[i]]++; });
    const sl = []; for (let s = 1; s <= 114; s++) if (cnt[s]) sl.push(s);
    $('#topic-out').innerHTML = `<h2>${esc(t.name)}</h2><div class="muted small">الجذور: ${esc((t.roots || []).join('، ') || '—')} · ألفاظ في نص الآية: ${esc((t.terms || []).join('، ') || '—')} · ألفاظ في التفسير الميسّر: ${esc((t.meaning || []).join('، ') || '—')}</div>
      <div class="summary">${vs.length} آية في ${sl.length} سورة · مجموع الجُمّل: <b>${fmt(total)}</b> · ${statsOf(total)}</div>
      <h3>التوزيع على السور</h3>${bars(Array.from({ length: 114 }, (_, s) => per[s + 1]), SURAS.map(s => s.name))}
      <div class="list">${sl.map(s => `<a data-sura="${s}">${esc(SURAS[s - 1].name)}</a><small> ${cnt[s]} آية · ${fmt(per[s])}</small>`).join(' · ')}</div>
      <h3>الآيات</h3>${vs.slice(0, 300).map(i => verseRow(i)).join('')}${more(vs.length, 300)}`;
  }
  function initTopics() {
    renderTopicList();
    $('#topic-list').addEventListener('click', e => {
      const a = e.target.closest('[data-t]'); if (a) return openTopic(+a.dataset.t);
      const d = e.target.closest('[data-del]'); if (d && confirm('حذف الموضوع «' + d.dataset.del + '»؟')) { localStorage.setItem(LT, JSON.stringify(userTopics().filter(t => t.name !== d.dataset.del))); renderTopicList(); }
    });
    bindVerseList($('#topic-out'));
    $('#topic-form').addEventListener('submit', e => {
      e.preventDefault();
      const name = $('#t-name').value.trim(); if (!name) return;
      const split = s => s.split(/[،,]/).map(x => x.trim().replace(/\s+/g, '')).filter(Boolean);
      const t = { name, roots: split($('#t-roots').value), terms: $('#t-terms').value.split(/[،,]/).map(x => x.trim()).filter(Boolean), meaning: $('#t-meaning').value.split(/[،,]/).map(x => x.trim()).filter(Boolean) };
      if (!t.roots.length && !t.terms.length && !t.meaning.length) return alert('أدخل جذرًا أو لفظًا واحدًا على الأقل');
      const list = userTopics().filter(x => x.name !== name); list.push(t); localStorage.setItem(LT, JSON.stringify(list));
      e.target.reset(); renderTopicList(); openTopic(allTopics().findIndex(x => x.name === name));
    });
  }

  // ---------- تبويب: الإعدادات ----------
  function renderSettings() {
    const box = $('#settings-out');
    box.innerHTML = `<label>إعداد مسبق: <select id="set-preset">${Object.entries(CFG.presets).map(([k, p]) => `<option value="${k}" ${settings.preset === k ? 'selected' : ''}>${esc(p.name)}</option>`).join('')}</select></label>
      <label>نظام الترتيب: <select data-opt="system">${Object.entries(CFG.systems).map(([k, s]) => `<option value="${k}" ${settings.system === k ? 'selected' : ''}>${esc(s.name)}</option>`).join('')}</select></label>
      ${Object.entries(CFG.options).map(([k, o]) => `<label>${esc(o.label)}: <select data-opt="${k}">${Object.entries(o.choices).map(([c, t]) => `<option value="${c}" ${settings[k] === c ? 'selected' : ''}>${esc(t)}</option>`).join('')}</select></label>`).join('')}
      <h3>جدول قيم الحروف (يمكن تعديل أي قيمة)</h3>
      <div class="ltable">${Object.entries(CFG.systems[settings.system].values).map(([c, v]) => { const ov = (settings.overrides || {})[c]; return `<label class="lcell ${ov !== undefined ? 'changed' : ''}"><b>${c}</b><input type="number" data-letter="${c}" value="${ov !== undefined ? ov : v}"></label>`; }).join('')}</div>
      <p><button class="ghost" id="reset-ov">إعادة القيم الأصلية للحروف</button></p>
      <h3>قيم الصور الخاصة بحسب الإعدادات الحالية</h3>
      <div class="letters">${['ء', 'أ', 'إ', 'آ', 'ٱ', 'ؤ', 'ئ', 'ة', 'ى'].map(c => `<span class="lchip"><b>${c}</b><i>${E.letterValue(c)}</i></span>`).join('')}</div>
      <h3>التصدير (CSV يفتح في Excel)</h3>
      <p><button class="ghost" data-exp="verses">الآيات</button> <button class="ghost" data-exp="words">كل الكلمات (77 ألف صف)</button> <button class="ghost" data-exp="unique">الكلمات المختلفة</button> <button class="ghost" data-exp="suras">السور</button> <button class="ghost" data-exp="juz">الأجزاء</button> <button class="ghost" data-exp="letters">الحروف</button></p>`;
    $('#set-preset').onchange = e => { settings = presetSettings(e.target.value); saveSettings(); refreshAll(); };
    $$('[data-opt]', box).forEach(s => s.onchange = () => { settings[s.dataset.opt] = s.value; if (s.dataset.opt === 'system') settings.overrides = {}; saveSettings(); refreshAll(); });
    $$('[data-letter]', box).forEach(inp => inp.onchange = () => {
      const c = inp.dataset.letter, v = +inp.value; settings.overrides = settings.overrides || {};
      if (v === CFG.systems[settings.system].values[c]) delete settings.overrides[c]; else settings.overrides[c] = v;
      saveSettings(); refreshAll();
    });
    $('#reset-ov').onclick = () => { settings.overrides = {}; saveSettings(); refreshAll(); };
    $$('[data-exp]', box).forEach(b => b.onclick = () => exportCsv(b.dataset.exp));
  }
  function exportCsv(kind) {
    const q = s => `"${String(s ?? '').replace(/"/g, '""')}"`;
    let rows = [];
    if (kind === 'verses') { rows.push(['السورة', 'رقم السورة', 'الآية', 'الجزء', 'الحزب', 'الصفحة', 'النص', 'الجمل', 'عدد الحروف', 'عدد الكلمات']); for (let i = 0; i < N; i++) rows.push([SURAS[verseSura[i] - 1].name, verseSura[i], verseAya[i], juzOf[i], hizbOf[i], pageOf[i], verseWords(i).join(' '), D.vv[i], D.vl[i], D.vw[i]]); }
    if (kind === 'words') { rows.push(['رقم السورة', 'الآية', 'رقم الكلمة', 'الكلمة', 'الجمل', 'الجذر', 'النطق', 'المعنى']); for (let i = 0; i < N; i++) { const ws = verseWords(i), inf = verseWordInfo(i); ws.forEach((w, k) => rows.push([verseSura[i], verseAya[i], k + 1, w, D.wv[i][k], inf[k] ? inf[k][0] : '', inf[k] ? inf[k][1] : '', inf[k] ? inf[k][2] : ''])); } }
    if (kind === 'unique') { rows.push(['الكلمة', 'الجمل', 'التكرار']); D.uniq.forEach(u => rows.push([u.text, u.value, u.count])); }
    if (kind === 'suras') { rows.push(['رقم', 'السورة', 'النوع', 'ترتيب النزول', 'الآيات', 'الجمل']); SURAS.forEach(s => rows.push([s.n, s.name, s.type, s.order, s.ayas, D.sura[s.n]])); }
    if (kind === 'juz') { rows.push(['الجزء', 'الجمل']); for (let j = 1; j <= 30; j++) rows.push([j, D.juz[j]]); }
    if (kind === 'letters') { rows.push(['الحرف', 'التكرار', 'المجموع']); D.letterStats.forEach((o, c) => rows.push([c, o.count, o.sum])); }
    rows.unshift(['# الإعدادات: ' + currentPresetLabel() + ' — ' + JSON.stringify(settings)]);
    const blob = new Blob(['﻿' + rows.map(r => r.map(q).join(',')).join('\r\n')], { type: 'text/csv;charset=utf-8' });
    const a = document.createElement('a'); a.href = URL.createObjectURL(blob); a.download = `abjad-${kind}.csv`; a.click();
  }

  // ---------- التبويبات ----------
  let current = 'browse';
  function switchTab(t) {
    current = t; $$('.tabs button').forEach(b => b.classList.toggle('active', b.dataset.tab === t));
    $$('.tab').forEach(s => s.classList.toggle('hidden', s.id !== 'tab-' + t));
    if (t === 'stats') runStats(); if (t === 'settings') renderSettings();
  }
  function refreshAll() {
    recompute(); topicCache.clear();
    renderSettings(); renderTopicList(); renderCompare(); runCalc();
    if (current === 'browse') { const n = +$('#sura-select').value, j = +$('#juz-select').value; j ? openJuz(j) : openSura(n); }
    if (current === 'stats') runStats();
    if (current === 'search' && $('#search-out').innerHTML) runSearch();
  }

  function init() {
    recompute();
    $$('.tabs button').forEach(b => b.onclick = () => switchTab(b.dataset.tab));
    $('#modal').addEventListener('click', e => { if (e.target.id === 'modal' || e.target.closest('.close')) closeModal(); });
    document.addEventListener('keydown', e => { if (e.key === 'Escape') closeModal(); });
    initBrowse(); initCalc(); initSearch(); initStats(); initCompare(); initTopics();
    openSura(1); switchTab('browse');
    $('#loading').remove();
  }
  init();
})();
