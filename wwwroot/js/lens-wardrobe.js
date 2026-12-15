(() => {
  'use strict';
  const $ = id => document.getElementById(id);
  const root = $('lens-wardrobe'); if (!root) return;
  const status = $('match-status'), results = $('match-results'), retry = $('match-retry');
  const t = root.dataset;
  let items = [], generation = 0, request = null;
  function el(tag, cls, text) { const n = document.createElement(tag); if (cls) n.className = cls; if (text !== undefined) n.textContent = text; return n; }
  function localUrl(value) { try { const u = new URL(value, location.href); return typeof value === 'string' && value.startsWith('/') && !value.startsWith('//') && u.origin === location.origin && !u.username && !u.password ? u.href : null; } catch { return null; } }
  function reset() { generation++; request?.abort(); request = null; results.replaceChildren(); status.textContent = ''; retry.hidden = true; root.removeAttribute('aria-busy'); }
  function render(data) {
    if (!Array.isArray(data.groups) || data.groups.length !== items.length) throw Error(t.error);
    const counts = {similar:0, alternative:0, missing:0, unknown:0};
    for (const group of data.groups) {
      const item = items[group.index]; if (!item || !Object.hasOwn(counts, group.status) || !Array.isArray(group.candidates)) throw Error(t.error);
      counts[group.status]++;
      const panel = el('article','match-drawer');
      const heading = el('div','match-heading');
      heading.append(el('h3','',`${group.index + 1}. ${item.name}`), el('span',`match-label match-${group.status}`,t[group.status]));
      panel.append(heading);
      const cards = el('div','match-cards');
      for (const candidate of group.candidates) {
        const details = localUrl(candidate.detailsUrl); if (!details) continue;
        const card = el('article','match-card');
        const placeholder = () => el('div','match-no-photo',t.nophoto);
        const photo = localUrl(candidate.photoUrl);
        if (photo) {const image = el('img'); image.src = photo; image.alt = candidate.name; image.loading = 'lazy'; image.addEventListener('error',()=>image.replaceWith(placeholder()),{once:true}); card.append(image);} else card.append(placeholder());
        card.append(el('strong','',candidate.name),el('p','',candidate.color),el('p','match-card-kind',candidate.similar?t.similar:t.alternative));
        const link = el('a','',t.details); link.href = details; card.append(link); cards.append(card);
      }
      panel.append(cards);
      // Hergebruik de bestaande winkelzoekactie; een klik start nog geen externe aanvraag.
      if (group.status !== 'similar' && window.lensShopping) window.lensShopping.addButton(panel,item,group.index);
      results.append(panel);
    }
    status.textContent = (data.wardrobeCount === 0 ? t.empty + ' ' : '') + t.summary.replace('{0}',counts.similar).replace('{1}',counts.alternative).replace('{2}',counts.missing).replace('{3}',counts.unknown);
  }
  async function compare() {
    reset(); if (!items.length) {root.hidden = true;return;}
    root.hidden = false; root.setAttribute('aria-busy','true'); status.textContent=t.working;
    const rev = generation, abort = new AbortController(); request=abort;
    try {
      const token=$('lens-form').querySelector('input[name="__RequestVerificationToken"]')?.value;
      if (!token) throw Error(t.error);
      const body=items.map(({name,color,searchQuery})=>({name,color,searchQuery}));
      const response=await fetch(t.url,{method:'POST',credentials:'same-origin',signal:abort.signal,headers:{'Content-Type':'application/json','RequestVerificationToken':token,Accept:'application/json'},body:JSON.stringify(body)});
      if (rev!==generation) return;
      if (response.status===422) throw Error(t.limit);
      if (!response.ok || !response.headers.get('content-type')?.includes('application/json')) throw Error(t.error);
      const data=await response.json(); if(rev!==generation)return; render(data);
    } catch(e) { if(rev===generation){results.replaceChildren();status.textContent=e.message===t.limit?t.limit:t.error;retry.hidden=false;} }
    finally {if(rev===generation){request=null;root.removeAttribute('aria-busy');}}
  }
  document.addEventListener('lens:clear',()=>{reset();items=[];root.hidden=true;});
  document.addEventListener('lens:detected',e=>{items=Array.isArray(e.detail)?e.detail.slice(0,8):[];compare();});
  retry.addEventListener('click',compare);
})();
