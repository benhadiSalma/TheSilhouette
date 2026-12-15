(() => {
  'use strict';
  const form=document.getElementById('lens-form'); if(!form) return;
  const file=document.getElementById('lens-file'), photo=document.getElementById('lens-photo'), preview=document.getElementById('lens-preview'), placeholder=document.getElementById('lens-placeholder'), boxes=document.getElementById('lens-boxes'), items=document.getElementById('lens-items'), status=document.getElementById('lens-status'), run=document.getElementById('lens-run');
  let objectUrl=null, pending=false; const initial=status.textContent;
  function clear(){document.dispatchEvent(new Event("lens:clear"));boxes.replaceChildren();items.replaceChildren();status.textContent=initial;}
  file.addEventListener('change',()=>{
    clear(); if(objectUrl) URL.revokeObjectURL(objectUrl); objectUrl=null; photo.hidden=true;placeholder.hidden=false;preview.removeAttribute('src');
    const f=file.files[0];if(!f)return;
    if(f.size>5*1024*1024||!['image/jpeg','image/png'].includes(f.type)){status.textContent=form.dataset.invalid;file.value='';return;}
    objectUrl=URL.createObjectURL(f);preview.src=objectUrl;photo.hidden=false;placeholder.hidden=true;
  });
  function el(tag,cls,text){const node=document.createElement(tag);if(cls)node.className=cls;if(text!==undefined)node.textContent=text;return node;}
  form.addEventListener('submit',async e=>{
    e.preventDefault();if(pending||!form.reportValidity())return;
    const data=new FormData(form);pending=true;run.disabled=true;file.disabled=true;clear();status.textContent=form.dataset.working;items.setAttribute('aria-busy','true');
    try{
      const response=await fetch(form.action,{method:'POST',body:data,credentials:'same-origin',headers:{Accept:'application/json'}});
      if(!response.headers.get('content-type')?.includes('application/json'))throw Error(form.dataset.error);
      const result=await response.json();if(!response.ok)throw Error(typeof result.message==='string'?result.message:form.dataset.error);
      if(!Array.isArray(result.items))throw Error(form.dataset.error);
      status.textContent=result.items.length?form.dataset.done:form.dataset.empty;
      document.dispatchEvent(new CustomEvent("lens:detected", {detail:result.items}));
      result.items.forEach((item,index)=>{
        const panel=el('article','lens-drawer');const heading=el('h2','',`${index+1}. ${item.name}`);panel.append(heading);
        panel.append(el('p','',`${form.dataset.color}: ${item.color || '—'} · ${form.dataset.cut}: ${item.cut || '—'}`));
        panel.append(el('p','lens-query',`${form.dataset.query}: ${item.searchQuery}`));
        if(window.lensShopping) window.lensShopping.addButton(panel,item,index);
        items.append(panel);
        if(Array.isArray(item.box)&&item.box.length===4&&item.box.every(v=>Number.isInteger(v)&&v>=0&&v<=1000)){
          const [y1,x1,y2,x2]=item.box;if(y2<=y1||x2<=x1)return;
          const marker=el('span','lens-marker',String(index+1));Object.assign(marker.style,{top:`${y1/10}%`,left:`${x1/10}%`,width:`${(x2-x1)/10}%`,height:`${(y2-y1)/10}%`});boxes.append(marker);
        }
      });
    }catch(error){status.textContent=error instanceof Error && error.message !== 'Failed to fetch'?error.message:form.dataset.error;}
    finally{pending=false;run.disabled=false;file.disabled=false;items.removeAttribute('aria-busy');}
  });
})();
