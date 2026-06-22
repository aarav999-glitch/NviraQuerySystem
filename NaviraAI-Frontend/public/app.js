/**
 * NaviraAI — Trading Intelligence Dashboard
 * Calls: GET /api/query/ask?question={question}
 */

const $ = id => document.getElementById(id);
const msgs  = $('msgs');
const qlist = $('qlist');
const afeed = $('afeed');
const inp   = $('inp');
const sbtn  = $('sbtn');

let qcount = 0, lastQ = '';
const sessId = 'NVR-' + Math.random().toString(36).slice(2,7).toUpperCase();
$('sid').textContent = sessId;

/* ── CLOCK ──────────────────────────────────────────── */
(function tick() {
  const n = new Date();
  $('clk').textContent  = n.toLocaleTimeString('en-IN', {hour:'2-digit',minute:'2-digit',second:'2-digit',hour12:false});
  $('clkd').textContent = n.toLocaleDateString('en-IN', {weekday:'short',day:'2-digit',month:'short'}).toUpperCase();
  setTimeout(tick, 1000);
})();

/* ── WELCOME MESSAGE ────────────────────────────────── */
appendAI(
  'Welcome to <strong>NaviraAI</strong>. I translate natural language into financial data insights.',
  `<div class="chips">
    <button class="chip" onclick="fillSend('show pnl for CC456')">show pnl for CC456</button>

    <button class="chip" onclick="fillSend('show position for CC123')">
      show position for CC123
    </button>

    <button class="chip" onclick="fillSend('show trade count for CC456')">
      show trade count for CC456
    </button>

    <button class="chip" onclick="fillSend('show margin status for CC789')">
      show margin status for CC789
    </button>

    <button class="chip" onclick="fillSend('show ledger balance for CC123')">
      show ledger balance for CC123
    </button>
  </div>`,
  'System'
);

/* ── KEYBOARD ───────────────────────────────────────── */
inp.addEventListener('keydown', e => {
  if (e.key === 'Enter') { e.preventDefault(); sendQ(); }
  if (e.key === 'ArrowUp') { e.preventDefault(); if (lastQ) inp.value = lastQ; }
});

$('clrchat').onclick = () => {
  msgs.innerHTML = '';
  appendAI('Conversation cleared. Ready for new queries.', '', 'System');
};
$('clrhist').onclick = () => {
  qlist.innerHTML = '<div class="est"><span>No queries yet</span></div>';
};

/* ── MAIN SEND ──────────────────────────────────────── */
async function sendQ() {
  const q = inp.value.trim();
  if (!q) { inp.style.outline = '1px solid #ef4444'; setTimeout(() => inp.style.outline = '', 500); inp.focus(); return; }

  setLoad(true);
  inp.value = '';
  lastQ = q;

  appendUser(q);
  const tid = appendTyping();

  const intent = detectIntent(q);
  const client = extractClient(q);

  addAct('intent', 'Intent Detected', intent);
  if (client) { addAct('client', 'Client Extracted', client); setMetric('mc2', client, 'tg'); }
  setMetric('mi', intent, 'tc');
  setTimeout(() => addAct('sql', 'SQL Executed', `SELECT * WHERE q='${q.slice(0,20)}'`), 320);

  try {

    const url =
        `http://localhost:5183/api/query/ask?question=${encodeURIComponent(q)}`;

    const res =
        await fetch(url, {
            method: 'GET',
            headers: {
                'Accept': 'text/plain'
            }
        });

    removeTyping(tid);

    if (!res.ok) {

        const et =
            await res.text().catch(() => `HTTP ${res.status}`);

        appendErr(et || `HTTP ${res.status}`);

        addAct(
            'err',
            'Request Failed',
            `HTTP ${res.status}`
        );

        setMetric(
            'mh',
            'DEGRADED',
            'ta'
        );
    }
    else {

        const d =
            await res.text();

        appendAI(
            'Query processed successfully. Financial data retrieved:',
            `<div class="rval">▶ ${esc(d)}</div>
             <div class="rraw">${esc(d)}</div>`,
            'NaviraAI'
        );

        addAct(
            'resp',
            'Response Returned',
            d.slice(0, 40) + (d.length > 40 ? '…' : '')
        );

        setMetric(
            'mh',
            'NOMINAL',
            'tg'
        );
    }
}
catch (e) {

    removeTyping(tid);

    const msg =
        e.message || 'Network error — backend may be offline';

    appendErr(msg);

    addAct(
        'err',
        'Network Error',
        msg.slice(0, 36)
    );

    setMetric(
        'mh',
        'OFFLINE',
        'tr'
    );
}

  qcount++;
  setMetric('mq', String(qcount));
  addHist(q, intent);
  setLoad(false);
  inp.focus();
  scroll();
}

/* ── MESSAGE BUILDERS ───────────────────────────────── */
function appendUser(t) {
  const r = mk('div', 'mrow user');
  r.innerHTML = `<div class="mav uav">YOU</div>
    <div class="bub ubub">${esc(t)}<div class="mt">${now()}</div></div>`;
  msgs.appendChild(r); scroll();
}

function appendAI(body, extra, label) {
  label = label || 'NaviraAI';
  const tagMap = { 'NaviraAI':'RESPONSE', 'System':'SYSTEM' };
  const tag = tagMap[label] || 'NLP ENGINE';
  const r = mk('div', 'mrow ai');
  r.innerHTML = `
    <div class="mav aav">
      <svg width="12" height="12" viewBox="0 0 24 24" fill="none">
        <path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5"
              stroke="#06b6d4" stroke-width="2" stroke-linejoin="round"/>
      </svg>
    </div>
    <div class="bub abub">
      <div class="ail">${esc(label)} <span class="atag">${tag}</span></div>
      <p>${body}</p>
      ${extra || ''}
      <div class="mt">${now()}</div>
    </div>`;
  msgs.appendChild(r); scroll();
}

function appendErr(msg) {
  const r = mk('div', 'mrow ai');
  r.innerHTML = `
    <div class="mav aav" style="background:rgba(239,68,68,.08);border-color:rgba(239,68,68,.3);color:#ef4444">
      <svg width="12" height="12" viewBox="0 0 24 24" fill="none">
        <circle cx="12" cy="12" r="10" stroke="#ef4444" stroke-width="2"/>
        <line x1="12" y1="8" x2="12" y2="12" stroke="#ef4444" stroke-width="2"/>
        <circle cx="12" cy="16" r="1" fill="#ef4444"/>
      </svg>
    </div>
    <div class="bub abub errbub">
      <div class="ail" style="color:#ef4444">NaviraAI <span class="atag" style="background:rgba(239,68,68,.1);border-color:rgba(239,68,68,.2)">ERROR</span></div>
      <p>Backend returned an error:</p>
      <div class="rraw" style="border-left-color:#ef4444;color:#fca5a5">${esc(msg)}</div>
      <p style="margin-top:7px;font-size:11px;color:var(--txm)">Verify backend is running at <code style="color:var(--cyan)">/api/query/ask</code></p>
      <div class="mt">${now()}</div>
    </div>`;
  msgs.appendChild(r); scroll();
}

function appendTyping() {
  const id = 't' + Date.now();
  const r  = mk('div', 'mrow ai'); r.id = id;
  r.innerHTML = `
    <div class="mav aav">
      <svg width="12" height="12" viewBox="0 0 24 24" fill="none">
        <path d="M12 2L2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5"
              stroke="#06b6d4" stroke-width="2" stroke-linejoin="round"/>
      </svg>
    </div>
    <div class="bub abub">
      <div class="ail">NaviraAI <span class="atag">PROCESSING</span></div>
      <div class="tdots"><div class="td"></div><div class="td"></div><div class="td"></div></div>
    </div>`;
  msgs.appendChild(r); scroll(); return id;
}
function removeTyping(id) { const e = document.getElementById(id); if (e) e.remove(); }

/* ── ACTIVITY FEED ──────────────────────────────────── */
const ICONS = { intent:'⚡', client:'👤', sql:'🗄', resp:'✓', err:'✕' };
const CLS   = { intent:'ai-intent', client:'ai-client', sql:'ai-sql', resp:'ai-resp', err:'ai-err' };

function addAct(type, label, detail) {
  const em = afeed.querySelector('.est'); if (em) em.remove();
  const d  = mk('div', `aitem ${CLS[type] || 'ai-resp'}`);
  d.innerHTML = `<div class="aico">${ICONS[type]||'●'}</div>
    <div class="ab">
      <div class="aty">${esc(label)}</div>
      <div class="adt" title="${esc(detail)}">${esc(detail)}</div>
      <div class="atm">${now()}</div>
    </div>`;
  afeed.insertBefore(d, afeed.firstChild);
  const all = afeed.querySelectorAll('.aitem');
  if (all.length > 40) all[all.length-1].remove();
}

/* ── QUERY HISTORY ──────────────────────────────────── */
function addHist(q, intent) {
  const em = qlist.querySelector('.est'); if (em) em.remove();
  qlist.querySelectorAll('.qitem').forEach(e => e.classList.remove('act'));
  const d = mk('div', 'qitem act');
  d.innerHTML = `<div class="qt" title="${esc(q)}">${esc(q)}</div>
    <div class="qm">${now()} · ${intent}</div>`;
  d.onclick = () => { inp.value = q; inp.focus(); };
  qlist.insertBefore(d, qlist.firstChild);
}

/* ── METRICS ────────────────────────────────────────── */
function setMetric(id, val, cls) {
  const e = $(id); if (!e) return;
  e.className = 'mv' + (cls ? ' '+cls : '');
  e.textContent = val;
}

/* ── UTILS ──────────────────────────────────────────── */
function setLoad(on) {
  sbtn.disabled = on; inp.disabled = on;
  sbtn.textContent = on ? '...' : 'Ask ↗';
}
function detectIntent(q) {
  q = q.toLowerCase();
  if (/pnl|profit|loss/.test(q))           return 'PNL_QUERY';
  if (/trade|position|open/.test(q))        return 'TRADE_SUMMARY';
  if (/balance|fund/.test(q))               return 'BALANCE_CHECK';
  if (/order|buy|sell/.test(q))             return 'ORDER_QUERY';
  if (/report|summary|history/.test(q))     return 'REPORT_GEN';
  if (/risk|exposure/.test(q))              return 'RISK_CHECK';
  return 'GENERAL_QUERY';
}
function extractClient(q) {
  const m = q.match(/\b([A-Z]{2,4}[\-]?\d{2,6})\b/);
  return m ? m[1] : null;
}
function esc(s) {
  return String(s||'').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
}
function mk(t, c) { const e = document.createElement(t); if (c) e.className = c; return e; }
function now() {
  return new Date().toLocaleTimeString('en-IN', {hour:'2-digit',minute:'2-digit',second:'2-digit',hour12:false});
}
function scroll() { setTimeout(() => msgs.scrollTo({top:msgs.scrollHeight,behavior:'smooth'}), 40); }

window.fillSend = t => { inp.value = t; sendQ(); };
window.sendQ    = sendQ;