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
  if(s.monsoon && s.reactionDamage && s.reacted && screenName==="board" && !info.data.local && !s.result)
    toast(t("Cảnh giới","Overwatch")+" · "+kinds()[s.units[s.reacted].k]+" −"+s.reactionDamage+" HP");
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
  if(!pilot && !options.grid && selected?.k!==8 && selected?.k!==7) return;
  function xy(x,y){
    const i=Math.max(0,Math.min(9,Math.floor(x))), j=Math.max(0,Math.min(10,Math.floor(y)));
    function sample(a){const p=(i+11*j)*2+a;
      return ((1-(x-i))*points[p]+(x-i)*points[p+2])*(1-(y-j))+
        ((1-(x-i))*points[p+22]+(x-i)*points[p+24])*(y-j)}
    return [sample(0)*innerWidth,sample(1)*innerHeight].join(",");
  }
  let paths="";
  for(const u of state.units){
    if(!u.hp || (u.k!==8 && !(state.modern && u.k===7)) || u.carrier || (pilot && u.side===selected.side)) continue;
    const x=u.pos%11,y=Math.floor(u.pos/11);
    const radius=u.k===7?1:2;
    const path=Array.from({length:80},(_,i)=>xy(x+radius*Math.cos(i*Math.PI/40),y+radius*Math.sin(i*Math.PI/40))).join(" ");
    paths+='<polygon points="'+path+'" stroke="'+(pilot||!u.side?"#ff6645":"#62b9ff")+'" fill="'+(pilot?"#fc452e26":"none")+'" opacity="'+(pilot||selected?.id===u.id?1:.45)+'"/>';
  }
  if(pilot && !inspectId) for(const m of info.moves.filter(m=>m.op===5)){
    const p=selected.pos,q=m.to;
    paths+='<polyline points="'+xy(p%11,Math.floor(p/11))+' '+xy(q%11,Math.floor(q/11))+'" stroke="#ff825b" fill="none"/>';
  }
  svg.innerHTML=paths;
}

function fieldNotes(){
  if(!state || state.monsoon || !state.advanced)return monsoonRules();
  return t("Chiến thuật nâng cao giữ ba lệnh mỗi lượt. Hạ Tư lệnh để thắng. Hai Sở chỉ huy mỗi bên có 12 HP như Chiến thuật. Đồi dừng bước, giảm 1 sát thương. Núi chặn quân mặt đất. Hố và tường giảm 2, bao cát giảm 1. Đá ngầm chặn tàu. Bộ binh, Dân quân và Công binh đứng riêng trong rừng tự ẩn. Đánh, rời rừng hoặc có địch ở một trong tám ô kề sẽ lộ. Đi vào rừng có quân ẩn sẽ mất lệnh để phát hiện, không gây sát thương. Mỗi vòng Đỏ và Xanh cùng chịu một thời tiết. Máy bay đi tối đa 4 ô lúc quang hoặc nhiều mây, 3 ô khi mưa, 2 ô khi bão."+frontierRules(),
    "Advanced tactics uses three orders. Defeat the commander to win. Both tactical modes have two 12 HP bases per side. Hills stop movement and absorb 1 damage. Peaks block ground movement. Pits and walls absorb 2, sandbags 1. Reefs block ships. Lone infantry, militia and engineers hide in groves until attacking, leaving or next to an enemy in any direction. Moving into a hidden occupant reveals it and spends the order without damage. Both sides share weather each round. Air range is 4 in clear or cloudy skies, 3 in rain and 2 in storms."+frontierRules());
}
function concealed(u,s){
  return s.advanced && u.hp && [2,3,4].includes(u.k) && !u.carrier && !u.exposed && s.tiles[u.pos]===6 &&
    !s.units.some(v=>v.hp>0 && (v.carrier===u.id || v.side!==u.side && (!s.monsoon || v.k!==9 && !v.carrier) &&
      Math.abs(v.pos%11-u.pos%11)<=1 && Math.abs(Math.floor(v.pos/11)-Math.floor(u.pos/11))<=1));
}
function areaName(code){
  return t("Đồng bằng|Đồi · −1|Núi đá|Hố · −2|Bao cát · −1|Tường · −2|Rừng|Đá ngầm|Công sự · −2|Nền công sự|Phế tích|Cầu|Cầu gãy|Giàn giáo",
    "Plain|Hill · −1|Peak|Pit · −2|Sandbags · −1|Wall · −2|Grove|Reef|Fort · −2|Foundation|Rubble|Bridge|Broken bridge|Scaffold").split("|")[code];
}
function forecastCard(s,u){
  const name=t("Quang|Mây|Mưa|Bão|Sương","Clear|Cloud|Rain|Storm|Mist").split("|");
  const pos=u.id ? "<br>"+areaName(s.tiles[u.pos])+soilLabel(s,u.pos)+(concealed(u,s)?t(" · Đang ẩn"," · Hidden"):"") : "";
  return '<button class="forecast" onclick="climateInfo()">'+(s.frontier?phaseName(s)+"<br>":"")+name[s.weather]+' · '+t("Bay ","Air ")+[4,4,3,2,4][s.weather]+
    '<br>'+t("Vòng sau","Next")+' → '+name[s.forecast]+pos+'</button>';
}
function climateInfo(){
  cmd("pause 1");
  const list=Array.from({length:state.frontier?13:7},(_,index)=>'<div>'+areaName(index+1)+'　'+
    state.tiles.flatMap((v,p)=>v===index+1?[coordinate(p)+(state.frontier?" ("+state.durability[p]+" HP)":"")]:[]).join(' · ')+'</div>').join('');
  modal(t("Địa hình · Vòng ","Terrain · Round ")+Math.ceil(state.turn/2),
    '<div class="hint">'+groundReport(state)+list+'</div><p>'+fieldNotes()+'</p>',"wide");
}
function climate(s){
  setMist(s);
  document.body.classList.toggle("field-light",!!s?.monsoon && options.fx && options.quality>0);
  document.body.dataset.sky=s?.monsoon && options.fx ? String(s.weather) : "";
  const wet=s?.advanced && !s.monsoon && s.weather>=2 && options.fx;
  document.body.dataset.rain=wet?s.weather:0;
}
function handover(){
  cmd("pause 1");
  modal(t("Chuyển máy cho phe ","Pass to ")+sides()[state.side],
    btn(t("Sẵn sàng","Ready"),"closeModal()","primary"),"handover","");
}
