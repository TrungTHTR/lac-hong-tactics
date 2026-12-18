"use strict";
let watchPreview=false, flightEnd=-1, rainBed=null;
function monsoonRules(){
  const captures=state && info?.data?.captureRevision!==2
    ? t("Ván cũ giữ luật khi lưu. ", "Old matches use their original rules. ")
    : t("Máy bay hạ máy bay, tàu hạ tàu hoặc hạ quân ở bờ c phải thế chỗ. Tàu có thể bắn tại chỗ vào đất liền và quân khác ngoài biển. Pháo chỉ được bắn tại chỗ ra biển a, b. Đồn bị phá thì Tư lệnh ở lại, không mất máu. ",
        "Advance after air duels, ship duels and naval kills on coastal file c. Ships may hold when firing inland or at other units at sea. Artillery may stay only against sea targets on a and b. When HQ falls, the commander stays unharmed. ");
  return captures+t("Mỗi lượt có ba lệnh. Hạ Tư lệnh để thắng. Mỗi Sở chỉ huy có 12 HP. Đồi cộng 1 tầm đánh, 1 tầm nhìn và giảm 1 sát thương. Hào cộng 1 tầm đánh và giảm 2 sát thương. Tầm cộng thêm cho phép quân mặt đất bắn tại chỗ, trừ Pháo binh. Tư lệnh và Sở chỉ huy không được cộng tầm. Đi vào đồi, đi qua hoặc rời hào, bùn và ngập nông tốn thêm một ô mỗi loại, luôn được đi tối thiểu một ô hợp lệ. Bùn và ngập nông tính chung một lần. Mở dự báo để xem các ô theo vòng. Máy bay đi 4 ô khi quang, mây hoặc sương, 3 khi mưa và 2 khi bão. Bắn tại chỗ là bay tới thả bom rồi trở về. Gặp vùng cấm, máy bay rơi trước khi thả bom. Máy bay vượt quân và rừng, không vào núi, không dừng, phát hiện hay đánh quân trong rừng. Tên lửa có thể phá rừng kể cả khi trống. Lệnh phá chỉ làm hỏng địa hình. Rừng che Bộ binh, Dân quân và Công binh đến khi lộ. Cảnh giới tốn một lệnh của quân chiến đấu mặt đất đứng riêng. Quân phản ứng một lần khi đối thủ dừng trong vùng quan sát được đánh dấu. Mỗi lần dừng có tối đa một phản ứng. Cảnh giới hết hạn khi đến lượt phe mình. ",
  "Three orders per turn. Defeat the commander to win. Each HQ has 12 HP. Hills grant +1 attack range, +1 sight and 1 cover. Trenches grant +1 attack range and 2 cover. Ground units except artillery may fire in place at bonus range. HQ and the commander gain no range. Entering hills, crossing or leaving trenches, and muddy or flooded ground cost one extra cell per category, with a minimum of one legal step. Mud and shallow flooding count together. Open the forecast for affected cells. Air range is 4 in clear, cloudy or misty weather, 3 in rain and 2 in storms. Fire in place flies out, drops a bomb and returns. A no-fly zone downs the aircraft before release. Aircraft can cross units and trees, never peaks. They cannot stop in, spot or attack into groves. Missiles can clear even empty groves. Clearing damages terrain only. Groves conceal infantry, militia and engineers until revealed. Overwatch costs one ground unit order. Respond once when an opponent stops inside the visible marked area. Only one response per arrival, expiring at the team's next turn. ")+frontierRules();
}
function soilLabel(s,p){
  if(!s.monsoon || ![0,10].includes(s.tiles[p]))return "";
  return ["",t(" · Bùn"," · Mud"),t(" · Ngập"," · Flood")][s.surface[p]];
}
function groundReport(s){
  if(!s.monsoon)return "";
  const row=(a,n)=>a.flatMap((v,p)=>v===n && [0,10].includes(s.tiles[p])?[coordinate(p)]:[]).join(" · ") || "—";
  return [s.surface,s.outlook].map((a,i)=>"<h3>"+(i?t("Vòng sau","Next round"):t("Vòng này","This round"))+"</h3>"+
    t("Bùn","Mud")+" · "+row(a,1)+"<br>"+t("Ngập nông","Shallow flood")+" · "+row(a,2)).join("")+"<hr>";
}
function updateRain(s){
  const wet=s?.monsoon && [2,3].includes(s.weather);
  if(!wet){rainBed?.pause();return;}
  if(!rainBed){rainBed=new Audio("audio/monsoon.ogg");rainBed.loop=true;}
  volume();
  if(rainBed.paused)rainBed.play().catch(()=>{});
}
function orderMode(type){
  skillMode=0;
  watchPreview=type==="watch"&&!watchPreview;
  working=type==="work"&&!working;
  flightEnd=-1;
  hud();
}
function monsoonLabels(){
  if(!info.sel||inspectId||working||watchPreview||state.units[info.sel].k!==9)return;
  const choices=new Set(info.moves.filter(available).map(m=>m.to));
  for(const el of labels.querySelectorAll("button[data-p]"))if(choices.has(+el.dataset.p)){
    el.onpointerenter=el.onfocus=()=>{flightEnd=+el.dataset.p;projectOrders()};
    el.onpointerleave=el.onblur=()=>{flightEnd=-1;projectOrders()};
  }
}
function projectOrders(){
  const svg=document.getElementById("ordersMap");
  if(!state?.monsoon||!info?.sel||inspectId||animating||points.length!==264){svg.replaceChildren();return}
  const X=p=>points[2*p]*innerWidth,Y=p=>points[2*p+1]*innerHeight;
  const unit=state.units[info.sel],p=unit.pos;
  let d="";
  const ring=(q,color,r)=>'<circle cx="'+X(q)+'" cy="'+Y(q)+'" r="'+r+'" stroke="'+color+'" fill="'+color+'44"/>';
  const cell=Math.hypot(X(61)-X(62),Y(61)-Y(62));
  if(watchPreview)for(const q of info.area)d+=ring(q,"#ffcc60",cell*.35);
  if(!working && unit.k===9) {
    for(const [q,v] of state.tiles.entries())if(v===2){
      const dx=Math.abs(q%11-p%11),dy=Math.abs(Math.floor(q/11)-Math.floor(p/11));
      if((!dx||!dy||dx===dy)&&Math.max(dx,dy)<=info.stride[unit.id])
        d+='<text x="'+X(q)+'" y="'+Y(q)+'" fill="#ffad81" text-anchor="middle">⊘</text>';
    }
    const q=flightEnd;
    if(q>=0){
      d+='<path d="M'+X(p)+' '+Y(p)+' Q '+((X(p)+X(q))/2)+' '+((Y(p)+Y(q))/2-cell*.95)+' '+X(q)+' '+Y(q)+'" fill="none" stroke="#e3f9ff" stroke-dasharray="5 3"/>';
    }
  }
  svg.innerHTML=d;
}
