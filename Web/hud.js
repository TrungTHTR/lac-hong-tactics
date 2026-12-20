"use strict";
// Board UI shared by the WebGL, WebView2 and Android players.
Object.assign(paths,{
  undo:"M9 4L3 10L9 16M4 10H14A6 6 0 0 1 20 16V20",
  eye:"M2 12Q12 -3 22 12Q12 27 2 12ZM15 12a3 3 0 1 1-6 0a3 3 0 1 1 6 0",
  dig:"M4 19L8 11L13 16L5 20ZM10 13L18 5M15 3L21 9M14 21H22L20 18H17Z",
  build:"M3 20V15H21V20ZM5 15V10H19V15M7 10V5H17V10M12 15V20M9 10V15M15 10V15",
  star:"M12 2L15 9L22 12L15 15L12 22L9 15L2 12L9 9Z",
  shield:"M12 2L21 6V11Q21 18 12 22Q3 18 3 11V6ZM8 12L11 15L16 9",
  about:"M22 12a10 10 0 1 1-20 0a10 10 0 1 1 20 0M11 11H12V17M10 17H14M12 7V7.5",
  cross:"M20 12a8 8 0 1 1-16 0a8 8 0 1 1 16 0M12 1V6M12 18V23M1 12H6M18 12H23M12 11V13",
  tiles:"M3 3H21V21H3ZM9 3V21M15 3V21M3 9H21M3 15H21",
  lines:"M3 5H21M3 12H21M3 19H21",
  log:"M3 5V11H9M3 11A9 9 0 1 1 5 18M12 7V12L16 14",
  orders:"M5 3H19V21H5ZM8 8H16M8 12H16M8 16H12",
  next:"M9 5L16 12L9 19", prev:"M15 5L8 12L15 19",
  sun:"M17 12a5 5 0 1 1-10 0a5 5 0 1 1 10 0M12 1V4M12 20V23M1 12H4M20 12H23M4 4L6 6M18 18L20 20M4 20L6 18M18 6L20 4",
  moon:"M20 15A9 9 0 0 1 9 3A10 10 0 1 0 20 15Z"
});
const skyName=i=>t("Trời quang|Nhiều mây|Mưa|Bão|Sương mù","Clear|Cloudy|Rain|Storm|Fog").split("|")[i];
function skyGlyph(i,night){
  const orb='<g class="orb" transform="translate(1 0) scale(.92)" stroke="#ffda87" stroke-width="1.6" stroke-linecap="round"><path fill="'+(night?"#fff1cc":"#ffc260")+'" d="'+paths[night?"moon":"sun"]+'"/></g>';
  const cloud='<path class="cloud" d="M9 21a4 4 0 0 1 1-8a7 7 0 0 1 13-2a5 5 0 1 1 2 10Z" fill="'+(i===3?"#98afc3":"#d4eafa")+'" stroke="#fff" stroke-width=".7"/>';
  const drops='<path class="rain" d="M13 24l-2 4M20 24l-2 4M27 24l-2 4" stroke="#7acaff" stroke-width="2.5" stroke-linecap="round"/>';
  return '<svg aria-hidden="true" viewBox="0 0 34 31">'+
    [('<g transform="translate(3 1) scale(1.25)">'+orb+'</g>'),orb+cloud,cloud+drops,
     cloud+'<path class="bolt" fill="#ffd076" d="M17 16H23L19 21H24L13 31L16 24H12Z"/>',
     '<path class="haze" d="M4 8H25M9 14H30M3 20H24M8 26H29" stroke="#c7dfef" stroke-width="3" stroke-linecap="round"/>'][i]+'</svg>';
}
function weatherDetails(s){
  const weather=i=>skyName(i)+" · "+t("Tầm bay ","Air range ")+[4,4,3,2,4][i];
  return '<div class="sky-detail">'+(s.frontier?phaseName(s)+" · ":"")+weather(s.weather)+"<br>"+
    t("Vòng sau","Next round")+" → "+weather(s.forecast)+'</div>';
}
function weatherPair(s){
  if(!s.advanced)return "";
  const next=t("Vòng sau","Next round"), label=skyName(s.weather)+" · "+next+" "+skyName(s.forecast);
  return '<button class="sky-pair forecast" title="'+label+'" aria-label="'+label+'" onclick="climateInfo()">'+
    skyGlyph(s.weather,s.night)+icon("next")+'<span>'+skyGlyph(s.forecast,s.frontier && (s.phase+1)%4>=2)+next+'</span>'+
    (s.frontier?'<span class="phase">'+icon(s.night?"moon":"sun")+phaseName(s).slice(2)+'</span>':"")+'</button>';
}
function unitSheet(){
  const u=state.units[inspectId||info.sel],s=state;
  if(!u?.id || animating)return;
  const country=u.side?info.data.blue:info.data.red;
  const stat=(label,n)=>'<span>'+label+'<b>'+n+'</b></span>';
  const stats=s.monsoon?'<div class="vitals">'+stat(t("Đi","Move"),info.stride[u.id])+
    stat(t("Đánh","Attack"),info.reach[u.id])+stat(t("Thấy","Sight"),info.sightRadius[u.id])+'</div>':"";
  const details=[countries()[country],coordinate(u.pos),s.tactical&&u.hp+" HP",
    u.hero&&t("Anh hùng","Hero"),s.advanced&&areaName(s.tiles[u.pos])+soilLabel(s,u.pos),
    concealed(u,s)&&t("Đang ẩn","Hidden"),u.watching&&t("Đang cảnh giới","Watching"),
    u.k===4&&s.frontier&&t("Đã xây ","Built ")+s.builders.filter(v=>v===u.side+1).length+"/4",
    u.k===2&&s.tactical&&t("Bơi tối đa 2 ô","Swim up to 2 cells"),
    u.k===9&&s.frontier&&t("Núi chắn đường bay. Vùng khuất có thể làm mất quân.","Peaks block flight. Hidden zones may down aircraft.")];
  const team=u.side?s.blueWait:s.redWait;
  const passive=s.doctrine?doctrine(country)[0]:null;
  cmd("pause 1");
  modal(kinds()[u.k],'<div>'+details.filter(Boolean).join(" · ")+'</div>'+stats+captureSummary()+
    (passive?'<div><b>◇ '+passive[0]+((s.spent&(1<<u.side))?t(" · Đã dùng"," · Used"):"")+'</b><br>'+passive[1]+'</div>'+
    (team?t("Hồi sau ","Ready in ")+team+t(" vòng"," rounds"):"")+
    btn(t("Học thuyết hai phe","Both doctrines"),"comparePilot()"):"")+
    '<div class="hint">'+(handheld?t("Kéo để xoay. Dùng hai ngón để dịch và thu phóng.","Drag to orbit. Use two fingers to pan and zoom."):
    t("Kéo để xoay · WASD hoặc phím mũi tên để dịch · Cuộn để zoom","Drag to rotate · WASD or arrows to pan · Scroll to zoom"))+'</div>',"unit-sheet");
}
function logSheet(){
  if(state.advanced && !(screenName==="replay" && !state.perspective))return;
  cmd("pause 1");
  const moves=info.data.moves.slice(0,info.frame).map((m,i)=>
    '<div>'+(i+1)+'　'+(m.skill?"✦ ":"")+(m.id?kinds()[state.units[m.id].k]+" "+
    (["→","×","⊙","+","—","↘ ×"][m.op]||names()[m.op])+" "+coordinate(m.to):"—")+
    (info.checks.includes(i+1)?t(" · Chiếu"," · Check"):"")+'</div>');
  modal(t("Nhật ký","Orders"),'<div class="history">'+(moves.reverse().join("")||"—")+'</div>');
}
function deckActions(s,u){
  const watch=info.moves.findIndex(m=>!m.skill&&m.op===11);
  const work=info.moves.some(m=>!m.skill && m.op>=6 && m.op<=10);
  let buttons="",tip="";
  const action=(key,label,call,active,help,national=false)=>{
    buttons+='<button class="ability'+(national?' national':'')+'" title="'+esc(help)+'" aria-pressed="'+active+'" onclick="'+call+'">'+icon(key)+'<span>'+label+'</span></button>';
  };
  if(watch>=0){
    const help=t("Phản ứng một lần trong vùng vàng, đến lượt sau.","React once inside the amber zone until your next turn.");
    action("eye",t("Cảnh giới","Overwatch"),"orderMode('watch')",watchPreview,help);
    if(watchPreview)tip=btn(t("Cảnh giới · 1 lệnh","Watch · 1 order"),"cmd('play "+watch+"')","primary");
  }
  if(work){
    const help=t("Chọn ô ◆ để xem lệnh.","Choose a ◆ to see orders.");
    action("build",t("Công trình","Field works"),"orderMode('work')",working,help);
    if(working)tip=help;
  }
  if(s.doctrine){
    const country=u.side?s.blueNation:s.redNation, card=doctrine(country), wait=u.side?s.blueWait:s.redWait;
    for(const k of [1,2]){
      const index=info.moves.findIndex(m=>m.skill===k);
      if(index<0 || wait)continue;
      const [name,help]=card[k];
      action(k===1?"star":country===0?"dig":"shield",name,"chooseSkill("+k+")",skillMode===k,help,true);
      if(skillMode===k)tip=info.moves[index].op===11?
        btn(t("Kích hoạt · 1 lệnh","Activate · 1 order"),"cmd('play "+index+"')","primary"):
        t("Chạm ô ✦ để dùng một lệnh.","Tap a ✦ cell to spend one order.");
    }
  }
  if(tip)tip='<div class="order-tip">'+tip+ib("close",t("Hủy","Cancel"),"orderMode('reset')")+'</div>';
  return {buttons,tip};
}

function portraitImage(u,extra=""){
  return '<span class="still '+([0,2,3,4].includes(u.k)?"person ":"")+extra+'"><img src="academy/unit-'+u.k+'.jpg" alt=""></span>';
}
function selectedDock(s,u,replay){
  if(!u.id)return "";
  const canAct=!inspectId && !info.ai && !replay && myTurn() && info.sel===u.id;
  const {buttons,tip}=canAct?deckActions(s,u):{buttons:"",tip:""};
  const group=s.units.filter(v=>v.hp>0 && (v.id===s.board[u.pos] || v.carrier===s.board[u.pos]));
  const team=u.side?s.blueWait:s.redWait;
  const passive=s.doctrine?doctrine(u.side?s.blueNation:s.redNation)[0]:null;
  const max=u.capacity || [8,10,5,4,5,9,6,6,6,6,10][u.k];
  const health=s.tactical?'<span class="life"><i style="width:'+Math.min(100,100*u.hp/max)+'%"></i></span>':"";
  const roster=group.length>1?'<div class="crew">'+group.filter(v=>v.id!==u.id).map(v=>
    '<button title="'+kinds()[v.k]+'" aria-label="'+kinds()[v.k]+'" onclick="selectPiece('+v.id+',true)">'+portraitImage(v)+'</button>').join("")+'</div>':"";
  const summary=canAct&&!skillMode?captureSummary():"";
  const waitLabel=t("Hồi sau ","Ready in ")+team+t(" vòng"," rounds");
  const passiveLabel=passive?passive.join(" · ")+((s.spent&(1<<u.side))?t(" · Đã dùng"," · Used"):""):"";
  const tags=[u.hero?"★":"",u.watching?"◎":"",concealed(u,s)?t("Ẩn","Hidden"):"",u.stance?"✦":""].filter(Boolean).join(" ");
  return '<div class="unit-dock">'+tip+
    '<button class="ident" onclick="unitSheet()" aria-label="'+kinds()[u.k]+' · '+coordinate(u.pos)+'">'+
    (options.quality>0?'<span class="live-face"></span>':portraitImage(u))+
    '<span class="identity"><strong>'+kinds()[u.k]+'</strong><span>'+coordinate(u.pos)+(s.tactical?" · "+u.hp+" HP":"")+" "+tags+'</span>'+health+'</span></button>'+
    roster+(buttons?'<div class="action-row">'+buttons+'</div>':"")+
    '<button class="unit-info" onclick="unitSheet()" title="'+(passive?esc(passiveLabel):t("Thông tin","Details"))+'" aria-label="'+t("Thông tin quân","Unit details")+'">'+
    icon("about")+(passive?'<span class="passive" title="'+(team?waitLabel:passive[0])+'">'+(team?"↻ "+team:"◇")+'</span>':"")+'</button></div>'+
    (summary?'<div class="readout">'+summary+'</div>':"");
}
function replayDock(s){
  const n=info.frame,total=info.data.moves.length;
  return '<div class="replay-dock">'+ib("prev",t("Lệnh trước","Previous order"),"cmd('seek "+Math.max(0,n-1)+"')")+
    n+" / "+total+ib("next",t("Lệnh sau","Next order"),"cmd('seek "+Math.min(total,n+1)+"')")+
    (s.frontier?[-1,0,1].map(i=>btn(i<0?t("Toàn bàn","All"):sides()[i],"cmd('pov "+i+"')",s.perspective===i+1?"on":"")).join(""):"")+'</div>';
}
let foldedTask=-1;
function taskCard(id){
  if(id<0)return "";
  const folded=foldedTask===id;
  return '<section class="objective'+(folded?' folded':'')+'">'+
    btn(t("Mục tiêu","Objective"),"foldedTask="+(folded?-1:id)+";hud()","task-title","orders")+
    (folded?"":'<p>'+objective(id)+'</p><div>'+btn(t("Gợi ý","Hint"),"hint()")+btn(t("Làm lại","Reset"),"study("+id+")")+'</div>')+'</section>';
}
function canUndo(){
  return screenName==="board" && !room && !pilotExample && !animating &&
    !info.ai && info.canUndo;
}
function undoMove(){
  if(!canUndo())return;
  cmd("undo");
}
function undoButton(toolbar=false){
  if(screenName!=="board" || room || pilotExample || (state.result && info.data.lesson<0))return "";
  const label=t("Đi lại","Undo");
  if(!toolbar)return canUndo()?btn(label,"undoMove()","undo-menu","undo"):"";
  const help=t("Lùi một lệnh","Undo one order")+(handheld?"":" · Ctrl+Z");
  return '<button class="undo-action" aria-label="'+label+'" title="'+help+'" aria-keyshortcuts="Control+Z Meta+Z" onclick="undoMove()"'+
    (canUndo()?"":" disabled")+'>'+icon("undo")+'<span>'+label+'</span></button>';
}
function hud(){
  const s=state,d=info.data,r=screenName==="replay",u=s.units[inspectId||info.sel];
  const active=s.side?d.blue:d.red,side=sides()[s.side],status=s.check?t("CHIẾU","CHECK"):
    info.ai?t("Máy đang tính…","Thinking…"):s.tactical?3-s.steps+t(" lệnh"," orders"):"";
  const title=r?t("Xem lại","Replay"):modeName(s.tactical,s.minimal,s.advanced);
  const end=s.tactical && !r && s.steps && !info.ai && myTurn();
  const log=d.lesson<0 && (!s.advanced || (r&&!s.perspective));
  const left=ib("minus",t("Thu nhỏ","Zoom out"),"cmd('zoom 2')")+ib("plus",t("Phóng to","Zoom in"),"cmd('zoom -2')")+
    ib("cross",t("Toàn cảnh","Reset view"),"fitBoard()");
  const right=(log?ib("log",t("Nhật ký","Orders"),"logSheet()"):"")+
    ib("tiles",t("Lưới","Grid"),"options.grid=!options.grid;apply();mark()")+ib("lines",t("Menu","Menu"),"pauseGame()");
  main.innerHTML=`<div class="battle-ui ${s.check?"checked":""} ${options.fx?"motion":""}">
    <header class="command-bar">
      <div>${ib("pause",t("Tạm dừng","Pause"),"pauseGame()")}${weatherPair(s)}${undoButton(true)}<span class="game-mode">${title}</span></div>
      <div class="initiative"><b>${r?t("Xem lại","Replay"):t("Lượt","Turn")} ${s.turn}</b>
        <strong class="${s.side?"blue":"red"}">${side} · ${countries()[active]}</strong>
        ${status?'<b class="turn-status">'+status+'</b>':""}</div>
      <div>${end?btn(t("Kết thúc lượt","End turn"),"cmd('end')","primary"):""}
        ${ib("settings",t("Cài đặt","Settings"),"settings()")}${ib("full",t("Toàn màn hình","Fullscreen"),"fullscreen()")}</div>
    </header>
    ${room?roomBadge():""}${taskCard(d.lesson)}
    <div class="nav-lens">${left}</div><div class="nav-game">${right}</div>
    ${selectedDock(s,u,r)}${r?replayDock(s):""}
  </div>`;
  attachPortrait(u.id);
  mark();
}

// Only measure on layout changes. The Unity camera consumes cached viewport
// coordinates instead of forcing the browser to reflow every frame.
function fitBoard(reset=true){
  if(reset)cmd("reset");
  // Reserve room for the command strip, especially on short landscape screens.
  const extra=Math.max(0,Math.min(6,(innerHeight<=570?72:98)*24/innerHeight-1.9));
  if(extra)cmd("zoom "+extra);
}
function fitPortrait(){
  const face=window.lhFace;
  if(!face?.node.isConnected)return;
  const b=face.node.getBoundingClientRect();
  face.rect=b.width && b.height?[b.left/innerWidth,1-b.bottom/innerHeight,b.width/innerWidth,b.height/innerHeight]:null;
}
const portraitLayout=new ResizeObserver(fitPortrait);
function attachPortrait(id){
  portraitLayout.disconnect();
  const node=main.querySelector(".live-face");
  window.lhFace=node?{node,id}:null;
  if(!node)return;
  portraitLayout.observe(node.closest(".unit-dock"));
  portraitLayout.observe(node);
  fitPortrait();
}
window.addEventListener("resize",fitPortrait);

// A long press is informational only. Suppress its compatibility click.
{
  let held,timer,origin;
  const cancel=()=>{clearTimeout(timer);origin=null;};
  main.addEventListener("pointerdown",e=>{
    cancel();held=null;
    const b=e.target.closest(".ability,.unit-info,.crew button");
    if(!b || !b.title)return;
    origin=e;
    timer=setTimeout(()=>{if(b.isConnected){held=b;toast(b.title);}},470);
  });
  main.addEventListener("pointermove",e=>{
    if(origin && Math.hypot(e.clientX-origin.clientX,e.clientY-origin.clientY)>9)cancel();
  });
  for(const event of ["pointerup","pointercancel","blur"])window.addEventListener(event,cancel,true);
  main.addEventListener("click",e=>{
    if(held?.contains(e.target)){e.preventDefault();e.stopImmediatePropagation();held=null;}
  },true);
  main.addEventListener("contextmenu",e=>{if(e.target.closest(".unit-dock"))e.preventDefault();});
}
