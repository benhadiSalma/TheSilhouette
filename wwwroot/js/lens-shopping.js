(() => {
  'use strict';
  const $ = id => document.getElementById(id);
  const root = $('lens-shopping'); if (!root) return;
  const piece = $('shop-piece'), type = $('shop-type'), consent = $('shop-consent'), run = $('shop-run'), crop = $('shop-crop'), status = $('shop-status'), results = $('shop-results'), filters = $('shop-filters'), site = $('shop-site'), budget = $('shop-budget'), sort = $('shop-sort'), preview = $('lens-preview');
  const t = root.dataset;
  let detections = [], matches = [], generation = 0, cropGeneration = 0, request = null, cropUrl = null;
  function el(tag, cls, text) { const n = document.createElement(tag); if (cls) n.className = cls; if (text !== undefined) n.textContent = text; return n; }
  function option(value, text) { const n = el('option', '', text); n.value = value; return n; }
  function safeUrl(value) { try { const u = new URL(value); return u.protocol === 'https:' && !u.username && !u.password ? u.href : null; } catch { return null; } }
  function boxFor(item) { const b = item?.box; return Array.isArray(b) && b.length === 4 && b.every(v => Number.isInteger(v) && v >= 0 && v <= 1000) && b[2] > b[0] && b[3] > b[1] ? b : null; }
  function selectedBox() { return piece.value === 'full' ? [0,0,1000,1000] : boxFor(detections[Number(piece.value)]); }
  function resetResults() { generation++; request?.abort(); request = null; run.disabled = false; matches = []; results.replaceChildren(); filters.hidden = true; status.textContent = ''; }
  function setCropUrl(blob) { if (cropUrl) URL.revokeObjectURL(cropUrl); cropUrl = blob ? URL.createObjectURL(blob) : null; crop.hidden = !cropUrl; if (cropUrl) crop.src = cropUrl; else crop.removeAttribute('src'); }
  // De originele foto blijft in de browser; alleen het gekozen, opnieuw gecodeerde JPEG-beeld wordt verstuurd.
  async function makeCrop() {
    await preview.decode();
    const b = selectedBox(); if (!b || !preview.naturalWidth || !preview.naturalHeight) throw Error(t.invalid);
    const [y1,x1,y2,x2] = b, w = preview.naturalWidth, h = preview.naturalHeight;
    const x = Math.floor(x1*w/1000), y = Math.floor(y1*h/1000), sw = Math.max(1, Math.ceil(x2*w/1000)-x), sh = Math.max(1, Math.ceil(y2*h/1000)-y);
    let scale = Math.min(1, 1200/Math.max(sw,sh));
    const canvas = document.createElement('canvas'), ctx = canvas.getContext('2d'); if (!ctx) throw Error(t.invalid);
    for (let i=0;i<8;i++) {
      canvas.width = Math.max(1,Math.round(sw*scale)); canvas.height = Math.max(1,Math.round(sh*scale));
      ctx.fillStyle = '#fff'; ctx.fillRect(0,0,canvas.width,canvas.height); ctx.drawImage(preview,x,y,sw,sh,0,0,canvas.width,canvas.height);
      for (const quality of [.87,.72,.56]) {
        const blob = await new Promise(resolve => canvas.toBlob(resolve,'image/jpeg',quality));
        if (blob && blob.type === 'image/jpeg' && blob.size <= 480000) return blob;
      }
      scale *= .72;
    }
    throw Error(t.invalid);
  }
  async function updateCrop() { const rev = ++cropGeneration; setCropUrl(null); try { const blob = await makeCrop(); if (rev === cropGeneration && !root.hidden) setCropUrl(blob); } catch { /* Een nieuwe poging volgt bij zoeken. */ } }
  function select(index) { piece.value = String(index); resetResults(); updateCrop(); root.scrollIntoView({behavior:'smooth',block:'start'}); piece.focus({preventScroll:true}); }
  window.lensShopping = {addButton(panel,item,index) { if (!boxFor(item)) return; const b = el('button','shop-piece-btn',t.search); b.type='button'; b.addEventListener('click',()=>select(index)); panel.append(b); }};
  document.addEventListener('lens:clear',()=>{resetResults();cropGeneration++;setCropUrl(null);root.hidden=true;consent.checked=false;detections=[];piece.replaceChildren();});
  document.addEventListener('lens:detected',e=>{detections=Array.isArray(e.detail)?e.detail:[];piece.replaceChildren(option('full',t.full));detections.forEach((item,i)=>{if(boxFor(item))piece.append(option(String(i),`${i+1}. ${item.name}`));});root.hidden=false;updateCrop();});
  piece.addEventListener('change',()=>{resetResults();updateCrop();}); type.addEventListener('change',resetResults);
  function render() {
    const selected = site.value, max = budget.value.trim() === '' ? null : Number(budget.value);
    const list = matches.filter(m => (!selected || m.source === selected) && (max === null || (Number.isFinite(max) && max >= 0 && typeof m.euroPrice === 'number' && m.euroPrice <= max)));
    if (sort.value === 'price') list.sort((a,b)=>(a.euroPrice ?? Infinity)-(b.euroPrice ?? Infinity));
    results.replaceChildren(); status.textContent = list.length ? t.count.replace('{0}',String(list.length)) : t.empty;
    for (const m of list) {
      const link = safeUrl(m.link); if (!link) continue;
      const card = el('article','shop-card'); const image = safeUrl(m.thumbnail);
      const fallback = () => el('div','shop-no-image','—');
      if(image) {const img=el('img');img.src=image;img.alt=m.title;img.loading='lazy';img.referrerPolicy='no-referrer';img.addEventListener('error',()=>img.replaceWith(fallback()),{once:true});card.append(img);} else card.append(fallback());
      card.append(el('p','shop-kind',m.exactImage?t.exact:t.visual),el('h3','',m.title),el('p','',m.source),el('p','shop-price',m.price||t.unknown));
      if(typeof m.inStock==='boolean') card.append(el('p','',m.inStock?t.instock:t.outstock));
      const a=el('a','',t.open);a.href=link;a.target='_blank';a.rel='noopener noreferrer';card.append(a);results.append(card);
    }
  }
  for(const field of [site,budget,sort]) field.addEventListener('input',render);
  run.addEventListener('click',async()=>{
    if(request) return; if(!consent.checked){status.textContent=t.consent;consent.focus();return;}
    resetResults();const rev=generation;const abort=new AbortController();request=abort;run.disabled=true;status.textContent=t.working;
    try {
      const blob=await makeCrop();if(rev!==generation)return;
      const token=$('lens-form').querySelector('input[name="__RequestVerificationToken"]')?.value;if(!token)throw Error(t.error);
      const data=new FormData();data.append('image',blob,'selection.jpg');data.append('consent','true');data.append('type',type.value);data.append('__RequestVerificationToken',token);
      const response=await fetch(t.url,{method:'POST',body:data,credentials:'same-origin',signal:abort.signal,headers:{Accept:'application/json'}});
      if(!response.headers.get('content-type')?.includes('application/json'))throw Error(t.error);
      const json=await response.json();if(rev!==generation)return;if(!response.ok)throw Error(typeof json.message==='string'?json.message:t.error);
      if(!Array.isArray(json.matches))throw Error(t.error);
      matches=json.matches.filter(m=>m&&typeof m.title==='string'&&typeof m.source==='string'&&safeUrl(m.link));
      site.replaceChildren(option('',t.all));[...new Set(matches.map(m=>m.source))].sort().forEach(s=>site.append(option(s,s)));budget.value='';sort.value='relevance';filters.hidden=!matches.length;render();
    } catch(e) {if(rev===generation)status.textContent=e.name==='AbortError'||e.message==='Failed to fetch'?t.error:e.message||t.error;}
    finally {if(rev===generation){request=null;run.disabled=false;}}
  });
})();
