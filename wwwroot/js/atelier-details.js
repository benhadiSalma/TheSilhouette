// Verbeter alleen het optionele categorie-filter; behoud de native select zonder JS.
(() => {
    'use strict';
    const select = document.getElementById('wardrobeCategory');
    if (!select || select.multiple || select.required || select.disabled || !select.options.length) return;
    const wrap = document.createElement('div'); wrap.className = 'ts-filter-select';
    const trigger = document.createElement('button'); trigger.type = 'button'; trigger.className = 'ts-filter-trigger';
    trigger.setAttribute('aria-haspopup','listbox'); trigger.setAttribute('aria-expanded','false');
    const label = select.getAttribute('aria-label') || select.labels?.[0]?.textContent?.trim() || select.options[0].textContent;
    const current = document.createElement('span'); const arrow = document.createElement('span'); arrow.textContent = '⌄'; arrow.setAttribute('aria-hidden','true'); trigger.append(current,arrow);
    const list = document.createElement('div'); list.className = 'ts-filter-list'; list.id = 'ts-wardrobe-category-options'; list.setAttribute('role','listbox'); list.setAttribute('aria-label',label); list.hidden = true;
    trigger.setAttribute('aria-controls',list.id);
    const options = Array.from(select.options).map((option,index) => {
        const button = document.createElement('button'); button.type = 'button'; button.setAttribute('role','option'); button.tabIndex = -1; button.textContent = option.textContent; button.disabled = option.disabled || (option.parentElement.tagName === 'OPTGROUP' && option.parentElement.disabled);
        button.addEventListener('click',() => { select.selectedIndex = index; sync(); select.dispatchEvent(new Event('change',{bubbles:true})); close(true); }); list.append(button); return button;
    });
    function sync(){ const text = select.selectedOptions[0]?.textContent || ''; current.textContent = text; trigger.setAttribute('aria-label',`${label}: ${text}`); options.forEach((b,i)=>b.setAttribute('aria-selected',String(i===select.selectedIndex))); }
    function close(focus){ list.hidden=true; trigger.setAttribute('aria-expanded','false'); if(focus) trigger.focus(); }
    function open(last=false){ list.hidden=false; trigger.setAttribute('aria-expanded','true'); const available=options.filter(b=>!b.disabled); const selected=options[select.selectedIndex]; (last?available.at(-1):selected&&!selected.disabled?selected:available[0])?.focus(); }
    trigger.addEventListener('click',()=>list.hidden?open():close(true));
    trigger.addEventListener('keydown',e=>{ if(e.key==='ArrowDown'||e.key==='ArrowUp'){ e.preventDefault(); open(e.key==='ArrowUp'); } });
    list.addEventListener('keydown',e=>{ const available=options.filter(b=>!b.disabled); const i=available.indexOf(document.activeElement); if(e.key==='Escape'){ e.preventDefault(); close(true); } else if(['ArrowDown','ArrowUp','Home','End'].includes(e.key)){ e.preventDefault(); const next=e.key==='Home'?0:e.key==='End'?available.length-1:e.key==='ArrowDown'?Math.min(i+1,available.length-1):Math.max(i-1,0); available[next]?.focus(); } else if(e.key==='Tab'){ close(true); } });
    document.addEventListener('pointerdown',e=>{if(!wrap.contains(e.target))close(false);});
    wrap.addEventListener('focusout',e=>{if(e.relatedTarget && !wrap.contains(e.relatedTarget))close(false);});
    select.addEventListener('change',sync); window.addEventListener('pageshow',sync);
    select.form?.addEventListener('reset',()=>setTimeout(sync,0));
    document.getElementById('wardrobeReset')?.addEventListener('click',()=>setTimeout(sync,0));
    select.after(wrap); wrap.append(trigger,list); sync(); select.hidden=true;
})();
