"use strict";
const pilotNations=[0,1,2,3,4,5,6,7,8,9,10], pilotMarks=["VN","US","SU","GB","DE","FR","CN","JP","KR","IN","IL"];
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
  3:[
    ["Hải đăng","Đêm, tàu trống trên biển thấy thêm ô biển thứ tư cùng cột.","Beacon","At night an empty ship at sea sees the fourth sea cell along its file."],
    ["Hải trình dài","Tàu trống đi 5 ô trên biển thông suốt. Đá ngầm và tàu chắn đường vẫn cản.","Full steam","An empty ship sails 5 clear open-sea cells. Reefs and vessels still block passage."],
    ["Quan sát bờ","Phòng không cảnh giới thêm 1 tầm nhìn, tối đa 4. Vùng cấm giữ nguyên.","Coast patrol","Air guard overwatch gains 1 sight up to 4. The no-fly zone is unchanged."]],
  5:[
    ["Đo đạc trận địa","Pháo binh trên đồi ban ngày thấy ô thứ tư theo bốn hướng thẳng.","Field survey","Artillery on a hill sees the fourth cell along each cardinal direction by day."],
    ["Pháo công thành","Pháo binh phá địa hình kề còn ít nhất 6 độ bền, gây 7 thay vì 5. Quân trên ô giữ nguyên máu.","Siege battery","Artillery deals 7 instead of 5 to adjacent terrain with at least 6 durability. Occupants are unharmed."],
    ["Dọn vật cản","Công binh gây 4 thay vì 3 độ bền lên bao cát, bụi cây hoặc móng kề.","Clear passage","Engineers deal 4 instead of 3 to adjacent bags, groves or foundations."]],
  6:[
    ["Giữ đầu cầu","Bộ binh dừng tại ô hỗn hợp không có che chắn giảm 1 sát thương cảnh giới đầu tiên mỗi vòng.","Bridgehead","Infantry stopping in uncovered mixed water reduce the first overwatch hit each round by 1."],
    ["Vượt bãi lầy","Bộ binh bơi 2 ô bỏ phí bùn hoặc ngập nông. Vẫn tính đồi và hào.","Marsh crossing","Infantry ignore mud and shallow floods on a two-cell swim. Hill and trench costs remain."],
    ["Mở đường","Công binh không chở quân đi thẳng 2 ô đất bằng khô cùng bờ, không xây trong lệnh.","Pioneer march","Unladen engineers move 2 clear dry plain cells in a straight line on the same bank. No building."]],
  8:[
    ["Trực đêm","Phòng không cảnh giới trên đồng bằng ban đêm thấy 3 ô. Vùng cấm giữ nguyên.","Night duty","Watching air guards on plains see 3 cells at night. The no-fly zone is unchanged."],
    ["Phản pháo","Tên lửa bắn tại chỗ bỏ 1 che chắn của Pháo binh hoặc Tên lửa địch đang thấy.","Counterbattery","A stationary missile strike ignores 1 cover against visible enemy artillery or missiles."],
    ["Hỏa điểm","Pháo binh cảnh giới thêm 1 ô quan sát, tối đa 3. Tầm bắn giữ nguyên.","Fire post","Artillery overwatch gains 1 sight up to 3. Attack range stays unchanged."]],
  9:[
    ["Quan sát sườn","Dân quân trên đồi ban đêm thấy ô thứ ba theo bốn đường chéo.","Flank watch","At night hillside militia see the third cell on each diagonal."],
    ["Đường sườn núi","Dân quân từ đồi đi chéo 2 ô đất bằng khô cùng bờ. Không cắt qua núi.","Ridge trail","Militia leave a hill for 2 diagonal dry plain cells on one bank. No cutting across peaks."],
    ["Qua hào","Xe tăng trống bỏ phí hào xuất phát, tối đa 2 ô. Vẫn tính mọi phí trên đường.","Trench exit","An unladen tank ignores its starting trench cost for up to 2 cells. Other costs apply."]],
  10:[
    ["Xác định mục tiêu","Tên lửa cảnh giới trên đồng bằng ban ngày thấy ô thứ ba theo bốn hướng thẳng.","Target ID","A missile unit watching from plains sees the third cell along each cardinal direction by day."],
    ["Công kích sở chỉ huy","Tên lửa bắn tại chỗ vào Sở chỉ huy gây 5 thay vì 4 trước che chắn. Quân đồn trú vẫn sống.","HQ strike","A stationary missile strike deals 5 instead of 4 to a visible HQ before cover. Its garrison survives."],
    ["Phá chốt","Pháo binh phá công sự kiên cố kề gây 6 thay vì 5 độ bền.","Bunker breach","Artillery deals 6 instead of 5 to an adjacent fort."]],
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
 const on=config.version===7;
 return btn((on?"✦ ":"◇ ")+t("Học thuyết quốc gia","National doctrines")+" · "+(on?t("Bật","On"):t("Tắt","Off")),"togglePilot()",on?"on":"")+
 (on?'<div class="row pilot-setup">'+btn(t("Thử 22 năng lực","Preview 22 orders"),"pilotLibrary()")+btn(t("Đối chiếu năng lực","Compare doctrines"),"comparePilot(true)")+'</div>':"");
}
function togglePilot(){
 config.version=config.version===7?5:7;
 if(config.version===7){
   if(!pilotNations.includes(config.red))config.red=0;
   if(!pilotNations.includes(config.blue))config.blue=1;
 }
 setup();
}
function pilotSelect(key,i){
 const on=config.version===7;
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
   3:"M30 17V44M19 25H41M13 31Q15 42 30 44Q45 42 47 31M26 13A4 4 0 1 1 34 13A4 4 0 1 1 26 13",
   5:"M15 37L39 13L46 20L22 44ZM17 18L43 44M12 22L21 13M35 46L45 36",
   6:"M13 23Q21 16 29 23T47 23M13 32Q21 25 29 32T47 32M18 40Q24 36 30 40T42 40",
   8:"M30 10V23M30 35V48M11 29H24M36 29H49M16 29A14 14 0 1 0 44 29A14 14 0 1 0 16 29",
   9:"M12 37L25 15L40 37ZM32 25L37 18L48 37H40M20 24L25 28L30 23",
   10:"M30 11L45 37H15ZM30 46L15 20H45Z",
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
 const latest=[3,5,6,8,9,10], roster=latest.concat(pilotNations.filter(n=>!latest.includes(n)));
 const rows=roster.map(n=>{
   const card=doctrine(n);
   const actions=[1,2].map(k=>btn('<span>'+(k===1?"I":"II")+'</span>'+card[k][0],"showExample("+n+","+k+")","example")).join("");
   return '<section data-nation="'+n+'"><div class="country-line"><small>'+countries()[n]+'</small>'+
    (latest.includes(n)?'<em>15B</em>':'')+'<details><summary>◇ '+card[0][0]+'</summary><p>'+card[0][1]+'</p></details></div>'+
    '<div class="row">'+actions+'</div></section>';
 });
 modal(t("Thao trường · VN-15B","Practice ground · VN-15B"),
   '<p>'+t("Chọn tên nội tại ◇ để đọc điều kiện. Thử lệnh chính (I) hoặc dự phòng (II) trong một tình huống riêng. Ván tự lưu được giữ nguyên.",
            "Open a passive ◇ for its conditions. Try a primary (I) or reserve (II) order in a separate position. Your autosave is preserved.")+
   '</p><div class="pilot-grid">'+rows.join("")+'</div>',"pilot-examples","menu()");
}
function showExample(n,k){
 const fixture=pilotExamples[n+"-"+k];
 pilotExample={...fixture,n,k,stage:0};
 launch({...fixture.data,local:true});
}
// Practice uses the same visible-state previews as the board. Save them before
// the order may hand control to the other side and change the fog of war.
function practiceOutcome(index){
 const {id,op,to}=info.moves[index], unit=state.units[id], cell=coordinate(to);
 const normal=info.moves.findIndex(m=>m.id===id && !m.skill && m.op===op && m.to===to);
 const compare=(label,start,end)=>{
   const plain=normal<0 || info.damage[normal]===end ? "" :
     t(" · lệnh thường còn "," · regular leaves ")+info.damage[normal];
   return label+" "+start+" → "+end+plain;
 };
 if(op===2){
   const hp=state.units[state.board[to]].hp;
   const plain=normal<0?"":t(" · lệnh thường còn "," · regular leaves ")+(hp-info.damage[normal])+" HP";
   return cell+" · "+hp+" → "+(hp-info.damage[index])+" HP"+plain;
 }
 if(op===11){
   const r=info.sightRadius[id];
   return [0,4].includes(pilotExample.n) ?
      t("Giảm 1 sát thương lần đầu","First hit reduced by 1") :
      t("Tầm nhìn ","Sight ")+r+" → "+(r+1);
 }
 if(op>=6)return compare(cell+t(" · độ bền"," · durability"),state.durability[to],info.damage[index]);
 const route=coordinate(unit.pos)+" → "+cell;
 return route+(normal<0?t(" · chỉ với năng lực"," · requires this order"):"")+
    (info.returnDamage[index]?" · −"+info.returnDamage[index]+" HP":"");
}
function practiceCounter(n,k){
 const hints=[
   [["Ép đối thủ phải giữ hai cầu cùng lúc.","Contest two bridges at once."],["Dùng đòn nhẹ trước khi dồn sát thương.","Lead with a light hit to expend the protection."]],
   [["Giữ phòng không trên đường bay trong mưa.","Cover the rainy flight path with air defense."],["Tránh ô trống sát vùng trinh sát.","Avoid open cells near the scout."]],
   [["Chặn lối ra khỏi đồi.","Block the exit from the hill."],["Chặn ô khô ở cuối đường kéo pháo.","Block the dry end of the tow route."]],
   [["Dùng tàu chặn luồng 5 ô hoặc núp sau đá ngầm.","Block the five-cell lane or screen behind a reef."],["Đi vòng qua vùng quan sát mới mở rộng.","Skirt the extended observation area."]],
   [["Đưa Pháo áp sát để phá bao cát.","Bring artillery close to break the sandbags."],["Dùng đòn nhẹ để phá thế phòng thủ.","Spend the protection with a light hit."]],
   [["Giữ Pháo đối phương cách công sự ít nhất 2 ô.","Keep enemy artillery at least two cells from the fort."],["Bảo vệ ô kề để Công binh khó áp sát.","Guard adjacent cells to keep engineers back."]],
   [["Đặt cảnh giới ở ô khô sau bến.","Cover the dry cell beyond the crossing."],["Chiếm ô giữa trên đường tiến của Công binh.","Occupy the middle cell of the engineer route."]],
   [["Canh cả đường chéo khi tàu cập bờ.","Watch the diagonals as the ship reaches shore."],["Chặn đường thẳng từ xe tăng.","Block straight exits from the tank."]],
   [["Rút Pháo khỏi tầm nhìn của địch.","Move artillery out of enemy sight."],["Tránh vùng quan sát mới của Pháo.","Avoid the extended artillery sight line."]],
   [["Chặn ô chéo đầu tiên dưới chân đồi.","Block the first diagonal cell below the hill."],["Buộc xe tăng rời hào qua đồi.","Force the tank to leave the trench uphill."]],
   [["Đẩy Tên lửa ra khỏi tầm bắn Sở chỉ huy.","Force missiles out of range of HQ."],["Khóa ô kề công sự trước khi Pháo áp sát.","Secure cells next to the fort before artillery arrives."]]
 ];
 return t(...hints[n][k-1]);
}
function practiceDebrief(ex){
 const next=3-ex.k,card=doctrine(ex.n);
 const line=countries()[ex.n]+" · "+card[ex.k][0];
 const swap=t("Thử ","Try ")+(next===1?"I":"II")+" · "+card[next][0];
 return '<section class="controls pilot-example debrief"><div aria-live="polite"><small>'+line+
   '</small><strong>'+ex.outcome+'</strong><div>'+t("Khắc chế · ","Counter · ")+practiceCounter(ex.n,ex.k)+'</div></div>'+
   '<div class="practice-actions">'+btn(t("Xem lại","Again"),"showExample("+ex.n+","+ex.k+")","primary")+
   btn(swap,"showExample("+ex.n+","+next+")","alternate")+btn(t("Thao trường","Practice ground"),"endExample()")+'</div></section>';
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
   ex.outcome=practiceOutcome(index);
   ex.stage=2;
   skillMode=ex.k;hud();
   const [name,rule]=doctrine(ex.n)[ex.k];
   main.innerHTML='<section class="controls pilot-example"><small>'+countries()[ex.n]+' · '+coordinate(state.units[ex.order.id].pos)+' → '+coordinate(ex.order.to)+'</small><span>'+rule+'</span>'+btn("✦ "+name,"cmd(\'play "+index+"\')","primary","play")+btn(t("Xem gần","Focus"),"focusExample()")+btn(t("Quay lại","Back"),"endExample()")+'</section>';
   climate(state);
   for(const b of labels.children)b.style.pointerEvents="none";
 }else {
   main.innerHTML=practiceDebrief(ex);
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
