"use strict";
let working=false, nightSounds=null, lastFog="";
const available=m=>skillMode?m.skill===skillMode && m.op!==11:!m.skill && m.op!==11 && !watchPreview && (m.op>=6)===working;
const phaseName=s=>t("☀ Bình minh|☀ Ban ngày|☾ Hoàng hôn|☾ Đêm khuya","☀ Dawn|☀ Day|☾ Dusk|☾ Midnight").split("|")[s.phase];
function frontierRules(){
 return t(" VN-11 có hai vòng ngày và hai vòng đêm. Tầm nhìn giảm một ô ban đêm, luôn thấy tám ô kề. Vị trí địch mất dấu được đánh ? trong một vòng. Trong sương mù chỉ hiện địa hình đã biết. Vùng cấm chưa phát hiện vẫn có hiệu lực. Chọn quân rồi bật Công trình, chọn ô kề và lệnh. Công binh dựng bao cát trong một lệnh, công sự hoặc cầu trong hai lượt và sửa 2 HP. Mỗi phe giữ tối đa bốn công trình xây thêm, cả hai phe dùng được. Phá địa hình tốn một lệnh, không gây sát thương cho quân. Núi thành đồi. Cầu gãy cần sửa hai giai đoạn. Bộ binh vẫn bơi được.",
 " VN-11 alternates two day and two night rounds. Night costs one vision cell, always revealing adjacent cells. A ? marks last contact for one round. Fog preserves last observed terrain. Unseen air zones remain dangerous. Select a unit, Field works, a neighbouring cell and an order. Engineers place sandbags in one turn, forts or bridges in two and restore 2 HP per repair. Four additional sites per team, usable by either side. Clearing terrain costs one order and never harms occupants. Peaks become hills. A broken bridge needs two stages. Infantry may still swim.");
}
function workLabel(op,p,i){
 let stage="";
 if(op===7)stage=state.tiles[p]===9?" 2/2":" 1/2";
 if(op===10)stage=state.tiles[p]===13?" 2/2":" 1/2";
 return names()[op]+stage+" → "+info.damage[i]+" HP";
}
function flightRisk(p){
 if(!state.frontier || !state.perspective)return false;
 const a=state.units[info.sel].pos,step=Math.sign(p%11-a%11)+11*Math.sign(Math.floor(p/11)-Math.floor(a/11));
 for(let q=a+step;step&&q>=0&&q<132;q+=step){
   if(!state.sight[q])return true;
   if(q===p)break;
 }
 return false;
}
function frontierControls(s,u,replay){
 if(replay) return '<div class="views">'+[-1,0,1].map(i=>btn(i<0?t("Toàn bàn","All"):sides()[i],"cmd('pov "+i+"')",s.perspective===i+1?"on":"")).join("")+'</div>';
 if(s.monsoon && u.id)return monsoonControls(s,u);
 if(!u.id)return '<small class="observe">'+t("Sương mù · ? vị trí cũ","Fog · ? last contact")+'</small>';
 const range=Math.max(1,[3,3,3,2,2,3,2,3,2,4,4][u.k]-(s.night?1:0));
 let text='<small>'+t("Tầm nhìn ","Sight ")+range+'</small>';
 if(!inspectId && info.moves.some(m=>m.op>=6)) {
    if(u.k===4)text+='<small>'+t("Đã xây ","Built ")+s.builders.filter(b=>b===u.side+1).length+'/4</small>';
    text+=btn(working?t("Trở lại di chuyển","Back to moves"):t("Công trình","Field works"),"working=!working;hud()",working?"primary":"on");
    if(working)text+='<span class="hint">'+t("Chọn ô ◆ để xem độ bền và lệnh.","Tap a ◆ to see durability and orders.")+'</span>';
 }
 if(!inspectId && u.k===9)text+='<span class="risk-note">'+t("Vùng cấm chưa thấy vẫn có thể làm mất quân.","Hidden zones can still down aircraft.")+'</span>';
 return text;
}
function setMist(s){
 updateRain(s);
 document.body.classList.toggle("night",!!s?.night);
 if(s?.night){
   if(!nightSounds){nightSounds=new Audio("audio/fireflies.ogg");nightSounds.loop=true;}
   volume();
   if(nightSounds.paused)nightSounds.play().catch(()=>{});
 }else nightSounds?.pause();
 projectMist();
}
function projectMist(){
 const fog=document.querySelector("#mist");
 if(!state?.frontier||!state.perspective||!state.sight?.length||points.length!==264){
    fog.hidden=true;lastFog="";return;
 }
 fog.hidden=false;
 const enhanced=options.quality>0&&options.fx;
 fog.classList.toggle("soft-mist",enhanced);
 const stamp=[state.seed,state.night,state.weather,info.frame,state.perspective,options.quality,options.fx,innerWidth,innerHeight,...points.slice(0,4),...points.slice(-4)].join();
 if(lastFog===stamp)return;
 lastFog=stamp;
 const scale=enhanced && options.quality===2 ? .72 : .5;
 fog.width=Math.ceil(innerWidth*scale);fog.height=Math.ceil(innerHeight*scale);
 const ctx=fog.getContext("2d");
 const xy=(x,y)=>{
   const i=Math.max(0,Math.min(9,Math.floor(x))),j=Math.max(0,Math.min(10,Math.floor(y)));
   const a=x-i,b=y-j;
   const sample=d=>{const k=(j*11+i)*2+d;
     return (1-b)*((1-a)*points[k]+a*points[k+2])+b*((1-a)*points[k+22]+a*points[k+24])};
   return [sample(0)*fog.width,sample(1)*fog.height];
 };
 // Only the projected sight mask drives the overlay. The renderer never sees hidden units.
 const mask=new Path2D();
 const shade=ctx.createLinearGradient(0,0,fog.width,fog.height);
 shade.addColorStop(0,"#183145");shade.addColorStop(.54,"#102232");shade.addColorStop(1,"#32485b");
 ctx.fillStyle=shade;ctx.strokeStyle="#1a3040";ctx.lineWidth=1.1;
 for(let p=0;p<132;p++) if(!state.sight[p]){
    let x=p%11,y=Math.floor(p/11);
    mask.moveTo(...xy(x-.5,y-.5));mask.lineTo(...xy(x+.5,y-.5));
    mask.lineTo(...xy(x+.5,y+.5));mask.lineTo(...xy(x-.5,y+.5));
    mask.closePath();
 }
 ctx.fill(mask);
 if(!enhanced){ctx.stroke(mask);return}
 ctx.clip(mask);
 const way=state.night?"111,156,190":"186,216,224";
 const stride=options.quality===2?3:5;
 for(let i=0;i<132;i+=stride){
   const [x,y]=xy((i*7)%11,Math.floor(i/11));
   const r=fog.width*(.08+.06*(.5+.5*Math.cos(i*2.83)));
   const edge=ctx.createRadialGradient(x,y,0,x,y,r);
   edge.addColorStop(0,"rgba("+way+",.24)");
   edge.addColorStop(.58,"rgba("+way+",.084)");
   edge.addColorStop(1,"rgba("+way+",0)");
   ctx.fillStyle=edge;ctx.fillRect(x-r,y-r,2*r,2*r);
 }
}
