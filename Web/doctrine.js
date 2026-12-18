"use strict";
const pilotNations=[0,1,2,4,7], pilotMarks=["VN","US","SU","","DE","","","JP"];
let skillMode=0;
function doctrine(n){
 const lines={
  0:[
    ["Bám trụ","Bộ binh hoặc Dân quân trên cầu giảm 1 sát thương bắn tại chỗ đầu tiên mỗi vòng.","Hold fast","Infantry or militia on a bridge reduce the first stationary hit each round by 1."],
    ["Giữ tuyến","Cầu, tường, bao cát, công sự nguyên vẹn được gia cố +2 một lần. Thiếu ít nhất 3 độ bền thì sửa +4.","Keep the line","Reinforce an intact bridge, wall, sandbag or fort by 2 once, or repair 4 when missing at least 3."],
    ["Đào hố cá nhân","Bộ binh cảnh giới trên đất bằng khô, giảm 1 sát thương đòn đánh đầu tiên.","Dig in","Infantry overwatch on dry plains reduces the first incoming hit by 1."]],
  1:[
    ["Quan sát ban đêm","Máy bay trống thấy 4 ô khi đêm quang. Bụi cây vẫn che quân.","Night optics","Empty aircraft see 4 cells on clear nights. Groves still hide troops."],
    ["Cửa sổ bay","Máy bay trống bay 4 ô trong mưa. Vẫn bị đánh chặn.","Flight window","Empty aircraft can fly 4 cells in rain. Interception still applies."],
    ["Tiền sát","Bộ binh cảnh giới được thêm 1 ô quan sát, tối đa 4.","Forward scout","Infantry on overwatch gain 1 sight, up to 4."]],
  2:[
    ["Giáp trước","Xe tăng đủ máu trên đất bằng khô giảm 1 sát thương cận chiến đầu tiên mỗi vòng.","Frontal armor","A full-health tank on dry plains reduces the first adjacent assault each round by 1."],
    ["Đà tiến","Xe tăng trống bỏ phí đồi, đi tối đa 2 ô.","Momentum","Unladen tanks ignore hill costs, up to 2 cells."],
    ["Kéo pháo","Pháo binh bỏ phí bùn và ngập nông, đi tối đa 3 ô.","Gun tow","Artillery ignores mud and shallow flooding, up to 3 cells."]],
  4:[
    ["Gia cố móng","Móng công sự đầu tiên mỗi vòng có 5 độ bền thay vì 4.","Footings","The first foundation each round has 5 durability instead of 4."],
    ["Tuyến chắn","Công binh dựng bao cát có 6 độ bền thay vì 4.","Strongpoint","Engineer places sandbags with 6 durability instead of 4."],
    ["Giữ chốt","Phòng không cảnh giới trên đất bằng khô, giảm 1 sát thương đòn đánh đầu tiên.","Hold position","Air guard overwatch on dry plains reduces the first hit by 1."]],
  7:[
    ["Bám bờ","Dân quân trên đất bằng khô kề ô hỗn hợp thấy 3 ô theo hướng thẳng ban ngày.","Coast watch","Militia on dry plains next to mixed water see 3 cells along cardinal lines by day."],
    ["Đổ bộ nhanh","Dân quân từ tàu ở ô hỗn hợp đi thẳng hoặc chéo 2 ô đất bằng khô cùng bờ. Khóa cả hai quân.","Rapid landing","Militia leave a ship on mixed water for 2 straight or diagonal dry plain cells on one bank. Both units are spent."],
    ["Rời xe","Bộ binh tách từ xe tăng trên đất bằng khô đi thẳng 2 ô đất khô cùng bờ. Khóa cả hai quân.","Dismount","Infantry dismount a tank across 2 straight dry plain cells on the same bank. Both units are spent."]]
 };
 return lines[n].map(([a,b,c,d])=>[t(a,c),t(b,d)]);
}
function doctrineSetup(){
 if(!config.advanced)return "";
 const on=config.version===6;
 return btn((on?"✦ ":"◇ ")+t("Học thuyết quốc gia","National doctrines")+" · "+(on?t("Bật","On"):t("Tắt","Off")),"togglePilot()",on?"on":"")+
 (on?'<div class="row pilot-setup">'+btn(t("Thử 10 năng lực","Preview 10 orders"),"pilotLibrary()")+btn(t("Đối chiếu năng lực","Compare doctrines"),"comparePilot(true)")+'</div>':"");
}
function togglePilot(){
 config.version=config.version===6?5:6;
 if(config.version===6){
   if(!pilotNations.includes(config.red))config.red=0;
   if(!pilotNations.includes(config.blue))config.blue=1;
 }
 setup();
}
function pilotSelect(key,i){
 const on=config.version===6;
 return select(sides()[i],on?pilotNations.map(n=>countries()[n]):countries(),on?pilotNations.indexOf(config[key]):config[key],
 "config."+key+"="+(on?"pilotNations[+this.value];setup()":"+this.value"));
}
function comparePilot(setupMode=false){
 const d=setupMode?config:info.data;
 const titles=t("Nội tại|Chủ động|Dự phòng","Passive|Primary|Reserve").split("|");
 const body=[d.red,d.blue].map((n,i)=>'<section><small>'+sides()[i]+' · '+countries()[n]+'</small>'+doctrine(n).map(([a,b],k)=>'<h3>'+titles[k]+' · '+a+'</h3><p>'+b+'</p>').join("")+'</section>').join("");
 modal(t("Học thuyết quốc gia","National doctrines"),'<p>'+t("Hai nhánh dùng chung hồi chiêu 5 vòng. Dùng ở vòng 2, sẵn sàng ở vòng 7. Mỗi lần tốn một lệnh. Cảnh giới và bảo vệ hết hạn khi phe đó trở lại lượt.","Both orders share a 5-round cooldown. Use in round 2, ready in round 7. Each costs one order. Overwatch and protection expire at your next turn.")+'</p><div class="pilot-pair">'+body+'</div>'+btn(t("Trở lại","Back"),setupMode?"setup()":"closeModal()"),"pilot-sheet",setupMode?"setup()":"closeModal()");
}
function chooseSkill(k){
 skillMode=skillMode===k?0:k;
 working=watchPreview=false;flightEnd=-1;
 hud();
}
function pilotHud(s,r){
 if(!s.doctrine)return "";
 const waits=[s.redWait,s.blueWait], nations=[s.redNation,s.blueNation],n=nations[s.side];
 let out=btn(nations.map((x,i)=>'<span class="'+(i?"blue":"red")+'">'+sides()[i]+' · '+pilotMarks[x]+' '+(waits[i]?waits[i]+'↻':'✦')+'</span>').join(" / "),"comparePilot()","pilot-clock");
 if(r || info.ai || inspectId || !info.sel || !myTurn())return out;
 const card=doctrine(n),u=s.units[info.sel];
 if(u.stance)out+='<small>✦ '+card[2][0]+'</small>';
 out+='<small>◇ '+card[0][0]+((s.spent&(1<<s.side))?t(" · Đã dùng"," · Used"):"")+'</small>';
 if(waits[s.side])return out+'<span class="hint">'+t("Hồi sau ","Ready in ")+waits[s.side]+t(" vòng"," rounds")+'</span>';
 for(const k of [1,2]){
   const move=info.moves.find(m=>m.skill===k);
   if(!move)continue;
   out+=btn((skillMode===k?"× ":"✦ ")+card[k][0],"chooseSkill("+k+")",skillMode===k?"primary":"on");
   if(skillMode===k){
     out+='<span class="hint">'+card[k][1]+'</span>';
     if(move.op===11)out+=btn(t("Kích hoạt · 1 lệnh","Activate · 1 order"),"cmd('play "+info.moves.indexOf(move)+"')","primary");
     else out+='<span class="hint">'+t("Chạm ô ✦ để dùng một lệnh.","Tap a ✦ cell to spend one order.")+'</span>';
   }
 }
 return out;
}
function rallyCue(line){
 const [n,k,side]=line.split(",").map(Number);
 document.querySelector(".pilot-cue")?.remove();
 const cue=document.createElement("div");
 cue.className="pilot-cue"+(options.fx?" pulse":"");
 cue.setAttribute("role","status");
 const emblem={
   0:"M8 34H52M13 35V42M47 35V42M13 34Q30 5 47 34M22 25V34M38 25V34",
   1:"M30 9L34 23L50 33V37L33 32L32 42L38 46H22L28 42L27 32L10 37V33L26 23Z",
   2:"M13 34L30 20L47 34M16 42L30 30L44 42M23 16L30 10L37 16",
   4:"M13 37V17H21V23H26V17H34V23H39V17H47V37H35V30H25V37Z",
   7:"M16 28A14 14 0 0 1 44 28M10 32Q15 27 20 32T30 32T40 32T50 32M17 40Q23 35 30 40T43 40"
 };
 cue.innerHTML='<svg viewBox="0 0 60 60" class="crest" fill="none" stroke="currentColor" stroke-width="2"><path d="M6 10 30 4 54 10V34L30 55 6 34Z"/><path d="'+emblem[n]+'"/></svg>'+'<div><small>'+sides()[side]+' · '+countries()[n]+'</small><b>'+doctrine(n)[k][0]+'</b></div>';
 document.body.append(cue);
 setTimeout(()=>cue.remove(),1750);
 if(!silent && options.voiceOn && options.voice){
   speech?.pause(); speech=new Audio("voices/order-"+n+"-"+k+".ogg");
   speech.volume=options.voice;spokenAt=performance.now();
   speech.onended=speech.onerror=()=>volume();
   speech.play().then(volume).catch(()=>volume());
 }
}
let pilotExample=null,returnToPilot=false;
function pilotLibrary(){
 pilotExample=null;
 const rows=pilotNations.map(n=>'<section><small>'+countries()[n]+'</small><div class="row">'+[1,2].map(k=>btn(doctrine(n)[k][0],"showExample("+n+","+k+")","example")).join("")+"</div></section>");
 modal(t("Thao trường · VN-15-1","Practice ground · VN-15-1"),'<p>'+t("Chọn một lệnh để xem tình huống từ ván AI. Mỗi ví dụ chỉ phát một lệnh, không ghi đè ván đang chơi.","Pick an order from AI play. Examples run one action and leave your autosave intact.")+'</p>'+rows.join(""),"pilot-examples","menu()");
}
function showExample(n,k){
 const fixture=pilotExamples[n+"-"+k];
 pilotExample={...fixture,n,k,stage:0};
 launch({...fixture.data,local:true});
}
function advanceExample(){
 const ex=pilotExample;
 if(!ex)return;
 if(dialog.firstChild)closeModal();
 if(ex.stage===0){
   ex.stage=1;
   setTimeout(()=>{if(pilotExample===ex)cmd("select "+ex.order.id)},0);
 }else if(ex.stage===1){
   const index=info.moves.findIndex(m=>m.to===ex.order.to && m.op===ex.order.op && m.skill===ex.k);
   if(index<0){endExample();toast(t("Lệnh không hợp lệ","Invalid order"));return;}
   ex.stage=2;
   skillMode=ex.k;hud();
   const [name,rule]=doctrine(ex.n)[ex.k];
   main.innerHTML='<section class="controls pilot-example"><small>'+countries()[ex.n]+' · '+coordinate(state.units[ex.order.id].pos)+' → '+coordinate(ex.order.to)+'</small><span>'+rule+'</span>'+btn("✦ "+name,"cmd(\'play "+index+"\')","primary","play")+btn(t("Xem gần","Focus"),"focusExample()")+btn(t("Quay lại","Back"),"endExample()")+'</section>';
   climate(state);
   for(const b of labels.children)b.style.pointerEvents="none";
 }else {
   main.innerHTML='<section class="controls pilot-example">'+btn(t("Xem lại","Again"),"showExample("+ex.n+","+ex.k+")","primary")+btn(t("Thao trường","Practice ground"),"endExample()")+'</section>';
   for(const b of labels.children)b.style.pointerEvents="none";
 }
}
function focusExample(){
 const m=pilotExample.order,p=state.units[m.id].pos;
 const x=(points[2*p]+points[2*m.to])/2,y=(points[2*p+1]+points[2*m.to+1])/2;
 if(Number.isFinite(x+y))cmd("gesture "+[x,y,.5,.5,.52].join(","));
}
function endExample(){
 returnToPilot=true;home();
}
