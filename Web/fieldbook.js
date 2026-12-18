"use strict";
// IDs 0–19 belong to the original course. Never use display positions as save keys.
const fieldCards = () => [
  [t("Giữ đỉnh đồi","Hold the high ground"), t("Dùng Xe tăng trên đồi g4 bắn tại chỗ vào g7.","Fire from the hill at g4 into g7 with the tank."),
   t("Quân chiến đấu mặt đất trên đồi được thêm một ô nhìn và một ô đánh, chịu ít hơn 1 sát thương. Xe tăng bắn tại chỗ ở tầm tăng thêm. Pháo binh hạ mục tiêu trên đất vẫn phải tiến vào. Đi vào hoặc đi ngang đồi tốn thêm một ô di chuyển.","Ground combat units on hills gain one sight and attack cell and take 1 less damage. Tanks fire in place at bonus range. Artillery still advances on a land kill. Entering or crossing hills costs one extra step."),"g4 g5 g6 g7",5,5],
  [t("Hỏa lực dưới hào","Trench fire"),t("Dân quân ở e5 bắn chéo đến g7 từ dưới hào.","Use the militia in the trench at e5 to fire diagonally at g7."),
   t("Hào giảm 2 sát thương và tăng một ô đánh cho quân chiến đấu mặt đất. Đi vào, qua hoặc rời hào đều làm giảm tầm đi. Hướng đánh của quân vẫn giữ nguyên. Xe tăng vẫn chỉ đánh ngang dọc.","Trenches absorb 2 damage and add one attack cell for ground combat units. Entering, crossing or leaving a trench costs movement. Directions still apply. A tank cannot fire diagonally."),"e5 f6 g7",3,7],
  [t("Chắn đường tiếp cận","Cover an approach"),t("Chọn Công binh g4, mở Công trình rồi đắp bao cát tại g5.","Select the engineer at g4, open Field works and place sandbags on g5."),
   t("Chọn ô đất trống kề Công binh. Bao cát giảm 1 sát thương ngay sau một lệnh. Công sự cần hai lệnh, đặt móng rồi hoàn thành, và giảm 2. Mỗi phe có tối đa bốn vị trí xây thêm. Cả hai bên đều có thể tận dụng chúng.","Choose adjacent vacant land. Sandbags absorb 1 damage after one order. Forts take two orders, foundation and completion, then absorb 2. Each side can build four sites. Both sides can use the cover."),"g4 g5",4,-1],
  [t("Giữ đầu cầu","Hold the bridge"),t("Tại f5, mở Công trình và sửa đầu cầu f6 từ 6 lên 8 HP.","Use Field works at f5 to repair f6 from 6 to 8 HP."),
   t("Hai đầu cầu dùng chung độ bền. Sửa chữa hồi 2 HP, tối đa 10. Nếu cầu đã gãy, hãy khôi phục hai lần để dựng giàn rồi hoàn thiện. Quân nặng cần cầu ở cột f hoặc h để vượt sông.","The two ends share durability. Repairs restore 2 HP up to 10. After collapse use Restore bridge twice for scaffolding and completion. Heavy units cross on files f or h."),"f5 f6 f7",4,-1],
  [t("Bố trí cảnh giới","Set overwatch"),t("Chọn Xe tăng h5, xem vùng vàng rồi xác nhận Cảnh giới.","Select the tank at h5, inspect the amber cells and confirm Overwatch."),
   t("Một quân chiến đấu mặt đất đứng riêng dành một lệnh để canh vùng thấy được. Khi địch dừng trong vùng, quân canh có thể bắn một lần. Mỗi lần dừng chỉ kích hoạt tối đa một phản ứng. Cảnh giới hết hạn khi đến lượt mình.","Spend one order on an independent ground combat unit. It can respond once to an enemy stopping in its visible arc. Only one response can trigger per arrival. Overwatch expires at your next turn."),"h5 h6 h7",5,2],
  [t("Khai quang","Clear the grove"),t("Dùng Tên lửa e5, chọn Công trình rồi phá rừng g5.","Use the missile at e5 and Field works to clear the grove at g5."),
   t("Rừng có thể ẩn Bộ binh, Dân quân và Công binh. Quân mặt đất đứng kề có thể phát hiện họ. Máy bay không thể trinh sát hay đánh vào rừng. Tên lửa có thể phá cả rừng trống. Phá chỉ giảm độ bền địa hình.","Groves can conceal infantry, militia and engineers. Adjacent ground units can reveal them. Aircraft cannot spot or strike into groves. Missiles can clear even empty groves. Clearing damages terrain only."),"e5 f5 g5",8,-1],
  [t("Hành lang bay","Air corridor"),t("Bay qua quân mình ở g5, thả bom vào g7 rồi trở về g4.","Cross the ally on g5, bomb g7 and return to g4."),
   t("Máy bay bay tối đa 4 ô, còn 3 khi mưa và 2 khi bão. Có thể vượt quân nhưng không xuyên núi. Phòng không và Tên lửa độc lập có bán kính cấm bay 1 và 2 ô. Cả đường thả bom đều có thể bị chặn. Dấu ? cảnh báo đường chưa trinh sát.","Aircraft fly up to 4 cells, 3 in rain and 2 in storms. Cross pieces but never peaks. Independent guards and missiles deny flight within 1 and 2 cells. Even a return strike can be intercepted. A ? marks an unscouted route."),"g4 g5 g6 g7",9,5],
  [t("Qua vùng nước","Swim across"),t("Cho Bộ binh từ c5 lặn qua b5 đến a5.","Dive from c5 through b5 to a5 with infantry."),
   t("Bộ binh trong Chiến thuật được bơi thêm một ô khi qua nước, nhưng không tăng tầm bắt. Hải quân có thể đi ở cột c và vùng hỗn hợp d6–e7, không qua được đá ngầm. Bùn và ngập trên đất giảm tầm đi, tính chung một lần.","Tactical infantry can swim an extra cell across water without extra capture range. Ships use file c and the mixed zone d6–e7 but cannot cross reefs. Mud and flooding together cost one step on land."),"c5 b5 a5",2,-1],
  [t("Trinh sát đêm","Night scouting"),t("Dùng một quân trinh sát để mở tầm nhìn cho hai khẩu pháo.","Send a scout to spot for two artillery units."),
   t("Hai vòng ngày xen hai vòng đêm. Ban đêm tầm nhìn giảm một ô, vẫn thấy các ô kề. Dấu ? giữ vị trí cuối trong một vòng. Khi chưa thấy đích, đừng dùng hết lệnh di chuyển trước khi tính số phát cần bắn.","Two day rounds alternate with two night rounds. Night reduces sight by one cell, keeping adjacent cells visible. A ? records the last contact for one round. Reserve enough orders for your firing team."),"k9 j9 i9 h9 g9",5,0],
  [t("Phối hợp ba quân","Combine three units"),t("Tính lượng sát thương sau che chắn của từng đòn.","Calculate each attack after cover."),
   t("Mỗi lượt có ba lệnh cho ba quân khác nhau. Đòn đánh luôn gây ít nhất 1 sát thương. Trước mục tiêu 8 HP dưới hào, hai đòn sức mạnh 5 chỉ gây tổng cộng 6. Một đòn sức mạnh 4 còn lại sẽ vừa đủ. Tư lệnh trong đồn sống sót nếu đồn bị phá.","Each turn allows three orders by distinct pieces. Every hit deals at least 1 damage. Two power-5 hits against 8 HP in a trench deal only 6 total. One more power-4 hit finishes the job. A garrisoned commander survives a destroyed HQ."),"g5 h5 i5",5,0],
];
const combinations=()=>t("Mũi giáp công|Đường chéo mở|Hải pháo ven sông|Hai gọng kìm|Vượt tuyến hào|Mưa trên đường băng|Dọn vùng cấm|Đồn cuối cùng|Phá tường trước|Bắn từ cao điểm|Trinh sát đêm|Ba mũi trong bão|Không chiến mở tầm|Đấu tàu trên biển|Giành bờ biển|Pháo vượt tuyến|Mở luồng vào bờ|Vượt cửa sông|Chiếm đầu cầu|Hải pháo mở đường|Giữ trống luồng tàu",
 "Pincer attack|Open diagonal|River guns|Double armour|Trench line|Rain on the runway|Silence the guard|Last headquarters|Breach first|High ground|Night scouting|Three in a storm|Air duel|Ship to ship|Seize the coast|Over the screen|Clear the sea lane|Across the estuary|Secure the bridge|Naval fire support|Keep the sea lane clear").split("|");
const tips=()=>t("Xe tăng và Bộ binh cộng đủ 8 sát thương.|Phối hợp đường chéo của Dân quân với pháo tầm xa.|Cho Hải quân và Pháo binh cùng đánh vào bờ.|Đồi giảm 1 sát thương mỗi lần trúng.|Hào giảm 2 mỗi đòn. Cần cả ba quân.|Trời mưa, máy bay chỉ đi được 3 ô.|Dùng Xe tăng hạ Phòng không trước khi bay.|Đồn còn 5 HP. Để dành hai lệnh đánh Tư lệnh.|Dùng Công trình để phá tường g8 trước khi tấn công.|Đánh từ đồi, đừng rời vị trí cao.|Đưa Xe tăng tới i9 để tìm địch trong sương.|Dùng tầm đánh cộng thêm của Phòng không dưới hào.|Hạ máy bay tại h8 để mở tầm cho Pháo binh f10.|Đánh chìm tàu b6, rồi quan sát d9.|Chiếm bờ c4 để thấy mục tiêu ở d8.|Vượt quân chắn f4, chiếm g4 để soi i6.|Pháo e4 bắn tại chỗ để hạ tàu b4. Tàu a3 theo đường chéo chiếm c5.|Hạ Xe tăng ở d7. Pháo d4 phải tới d7 để thấy f9.|Pháo f4 vượt quân ở f5, chiếm f7 để thấy h9.|Tàu b3 bắn tại chỗ vào Phòng không e3. Máy bay e2 có thể xuất kích.|Tàu b2 bắn tại chỗ vào Bộ binh b4. Nếu tiến vào b4, chính tàu mình sẽ chặn đường a3–c5.",
 "Combine tank and infantry for 8 damage.|Pair diagonal militia with distant artillery.|Use naval and artillery fire on the coast.|The hill absorbs 1 per hit.|The trench absorbs 2 per hit. Use all three units.|Rain limits the plane to 3 cells.|Destroy the air guard before flying.|HQ has 5 HP. Save two orders for the commander.|Use Field works to break the wall at g8 before attacking.|Shoot from the hill instead of moving off it.|Move the tank to i9 to spot the enemy in mist.|Use the extra range of the entrenched guard.|Win the duel at h8 to spot for the guns at f10.|Sink the ship at b6 to spot d9.|Take the coast at c4 to reveal d8.|Shoot over f4 and occupy g4 to spot i6.|Fire from e4 to sink the ship at b4, then sail from a3 to c5.|The gun at d4 must take d7 to spot f9.|Shoot over f5 and occupy the bridge at f7 to spot h9.|Fire inland from b3 to clear the air guard at e3. Launch from e2.|Fire from b2 at the infantry on b4 and stay put. Advancing would block your other ship from a3 to c5.").split("|");
// Keep all previously saved course IDs stable.
const shelterLesson=48;
const shelterTask=()=>t("Phá đồn g10 để chiếu Tư lệnh","Break HQ on g10 to give check");
const trainingIds=[0,1,2,3,4,5,6,7,shelterLesson,20,21,22,23,24,25,26,27];
const puzzleIds=[8,9,10,11,12,13,14,15,16,17,18,19,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,49];
// IDs persist across versions. The HQ tutorial sits between two puzzle IDs.
const combinationIndex=id=>puzzleIds.indexOf(id)-12;
const course=i=>trainingIds.includes(i)?trainingIds:puzzleIds;
function fieldGuide(index=0){
  stopFilm();
  const cards=fieldCards(),[title,task,body,path,first,last]=cards[index];
  const cells=path.split(" ");
  const row=cells.map((cell,i)=>{
    const k=i===0?first:i===cells.length-1?last:index===6&&i===1?3:-1;
    const icon=k<0?'<span>◆</span>':'<img alt="'+kinds()[k]+'" src="academy/unit-'+k+'.jpg">';
    return '<div>'+icon+'<b>'+cell+'</b></div>';
  }).join('<span aria-hidden="true">→</span>');
  modal(t("Sổ tay nâng cao","Advanced manual"),
    '<div class="field-guide"><div class="chapters">'+cards.map(([s],i)=>btn(String(i+1).padStart(2,"0")+"　"+s,"fieldGuide("+i+")",i===index?"on":"")).join("")+
    '</div><section><small>'+t("CHIẾN THUẬT NÂNG CAO","ADVANCED TACTICS")+'　·　'+(index+1)+'/10</small><h3>'+title+'</h3><p>'+body+'</p><div class="route">'+row+'</div><p>'+task+
    '</p><div class="row">'+btn(t("Thực hành","Practice"),'study('+ (index<8?20+index:index===8?38:32) +')','primary')+
    btn(t("Bài tiếp","Next"),"fieldGuide("+((index+1)%cards.length)+")")+'</div></section></div>',"wide handbook");
  const current=dialog.querySelector(".chapters .on");
  current.parentElement.scrollTop=current.offsetTop-current.parentElement.offsetTop-current.parentElement.clientHeight/2+current.clientHeight/2;
}
function objective(id){
  if(id===shelterLesson)return shelterTask();
  if(id<0)return "";
  if(id<8)return tutorials()[id];
  if(id<20)return t("Bắt Tư lệnh trong một nước.","Capture the commander in one move.");
  if(id<28)return fieldCards()[id-20][1];
  return combinations()[combinationIndex(id)]+" · "+t("Hạ Tư lệnh trong lượt này.","Defeat the commander this turn.");
}
function lessons(start) {
 const list=start?puzzleIds:trainingIds, done=mem.done||[], cut=start?12:9;
 const label=id=>id===shelterLesson?shelterTask():id<8?tutorials()[id]:id<20?kinds()[[2,3,5,6,9,4,8,7,10,6,9,5][id-8]]:id<28?fieldCards()[id-20][0]:combinations()[combinationIndex(id)];
 function group(ids,offset,title){
   return '<div class="split"><h3>'+title+'</h3><small>'+ids.filter(i=>done.includes(i)).length+'/'+ids.length+'</small></div><div class="levels">'+
    ids.map((id,i)=>btn('<b>'+String(offset+i+1).padStart(2,"0")+'</b>'+label(id)+(done.includes(id)?'<em>✓</em>':''),'study('+id+')')).join("")+'</div>';
 }
 modal(start?t("Giải thế cờ","Puzzles"):t("Huấn luyện","Training"),
   '<div class="row">'+btn(t("Luật thế chỗ","Capture rules"),"captureGuide(0,'"+(start?"puzzle":"training")+"')","primary")+btn(t("Sổ tay nâng cao","Advanced manual"),"fieldGuide()","on")+
   btn(t("Đến phần nâng cao","Jump to advanced"),"document.getElementById('advanced-list').scrollIntoView()")+'</div>'+
   group(list.slice(0,cut),0,start?t("Một nước quyết định","One move"):t("Cơ bản","Basics"))+
   '<div id="advanced-list">'+group(list.slice(cut,start?24:undefined),cut,start?t("Phối hợp 2–3 lệnh trong một lượt","Combine 2–3 orders in one turn"):t("Thực địa","Field practice"))+(start?group(list.slice(24,28),24,t("Thế chỗ để trinh sát","Capture to scout"))+group(list.slice(28),28,t("Biển, cửa sông và cầu","Sea, estuary and bridges")):"")+'</div>',"wide");
}
