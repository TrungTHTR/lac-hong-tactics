"use strict";
let lastFrame=-1, lastResult=0, signalTimer, cueTimer;
function scoreFrame(){
  if(lastFrame===info.frame && lastResult===state.result) return;
  lastResult=state.result;
  lastFrame=info.frame;
  clearTimeout(signalTimer);
  clearTimeout(cueTimer);
  const badge=$("#signal"), s=state, promoted=info.promotions||[];
  badge.replaceChildren();
  if(s.check || promoted.length){
    const warning=s.check ? (options.en?sides()[s.side]+" in check":"Chiếu Tư lệnh "+sides()[s.side]) : "";
    const heroes=promoted.map(i=>kinds()[s.units[i].k]+" "+coordinate(s.units[i].pos));
    badge.className=s.check?"warning":"award";
    badge.innerHTML='<strong>'+warning+'</strong>'+(heroes.length?
      '<span>★ '+t("Phong Anh hùng","New hero")+" · "+heroes.join(", ")+'</span>':"");
    signalTimer=setTimeout(()=>badge.replaceChildren(),2900);
    if(promoted.length) sound(11,3);
  }
  const bg=info.frame<6?"opening":"match";
  const cue=s.result&&s.result!==3 ? (!info.data.local&&s.result!==info.data.human+1 || room&&s.result!==room.side+1?"defeat":"victory")
    : s.check?"check":promoted.length?"honour":bg;
  if(track!==cue) musicFor(cue);
  if(cue!==bg && !s.result) cueTimer=setTimeout(()=>{if(state && !state.result && info.frame===lastFrame) musicFor(bg)},4900);
}

// Project two board-space unit vectors at each centre by interpolation.
// Draw the contour in the same coordinate system as the WebGL hit targets.
function projectZones(){
  const svg=$("#zones");
  svg.replaceChildren();
  if(!state || state.legacy || animating || points.length!==264) return;
  const selected=state.units[inspectId||info.sel], pilot=selected?.id && selected.k===9;
  if(!pilot && !options.grid && selected?.k!==8) return;
  function xy(x,y){
    const i=Math.max(0,Math.min(9,Math.floor(x))), j=Math.max(0,Math.min(10,Math.floor(y)));
    function sample(a){const p=(i+11*j)*2+a;
      return ((1-(x-i))*points[p]+(x-i)*points[p+2])*(1-(y-j))+
        ((1-(x-i))*points[p+22]+(x-i)*points[p+24])*(y-j)}
    return [sample(0)*innerWidth,sample(1)*innerHeight].join(",");
  }
  let paths="";
  for(const u of state.units){
    if(!u.hp || u.k!==8 || u.carrier || (pilot && u.side===selected.side)) continue;
    const x=u.pos%11,y=Math.floor(u.pos/11);
    const path=Array.from({length:80},(_,i)=>xy(x+2*Math.cos(i*Math.PI/40),y+2*Math.sin(i*Math.PI/40))).join(" ");
    paths+='<polygon points="'+path+'" stroke="'+(pilot||!u.side?"#ff6645":"#62b9ff")+'" fill="'+(pilot?"#fc452e26":"none")+'" opacity="'+(pilot||selected?.id===u.id?1:.45)+'"/>';
  }
  if(pilot && !inspectId) for(const m of info.moves.filter(m=>m.op===5)){
    const p=selected.pos,q=m.to;
    paths+='<polyline points="'+xy(p%11,Math.floor(p/11))+' '+xy(q%11,Math.floor(q/11))+'" stroke="#ff825b" fill="none"/>';
  }
  svg.innerHTML=paths;
}
