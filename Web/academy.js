"use strict";
// Each chapter uses an unmodified match recorded with Tools/record.cjs.
const chapters=()=>[
  [t("Làm quen bàn cờ","The board"),
   t("Đỏ đi trước. Mỗi bên có 19 quân ở Cổ điển và Chiến thuật. Tìm Tư lệnh ở g1 và g12. Chạm một quân để xem tên đầy đủ và các ô có thể đến. Kéo để xoay, dùng hai ngón để dịch và thu phóng. Trên máy tính, dịch bằng WASD hoặc phím mũi tên. Chọn Toàn cảnh để trở lại.",
   "Red opens. Classic and Tactical start with 19 units per side. Find the commanders on g1 and g12. Tap a piece for its name and destinations. Drag to rotate, pinch to zoom or pan with two fingers. Pan with WASD or arrows on desktop. Reset view restores the board.")],
  [t("Di chuyển và bắt quân","Moving and capturing"),
   t("Chạm một điểm sáng để đi ngay. Ở Cổ điển, mỗi lượt đi một nước. Khi có hai cách bắt, chọn Tiến vào để chiếm ô hoặc Bắn tại chỗ để giữ vị trí. Pháo binh, Tên lửa, Không quân và Hải quân có thể bắt qua quân chắn theo tầm của mình.",
   "Tap a highlighted point to move immediately. Classic allows one order per turn. If both captures are available, choose Advance to occupy the cell or Stay to keep your position. Artillery, missiles, aircraft and ships may capture over intervening pieces within range.")],
  [t("Sông, biển và cầu","River, sea and bridges"),
   t("Sông ngăn hàng 6 và 7. Pháo binh, Phòng không và Tên lửa phải đi qua cầu ở cột f, h hoặc nhờ Công binh. Hai cột a, b là biển. Chỉ ở Chiến thuật, Bộ binh được lặn xuống biển và bơi thêm một ô qua nước, không tăng tầm bắt. Cột c và vùng d6–e7 là địa hình hỗn hợp. Hải quân chỉ đi trên nước hoặc vùng hỗn hợp. Máy bay có thể bay qua biển và lên tàu.",
   "The river separates ranks 6 and 7. Artillery, air guards and missiles cross via bridges f and h or an engineer. Files a and b are sea. In Tactical only, infantry can dive into sea cells and swim an extra cell across water without extra capture range. File c and d6–e7 are mixed terrain. Ships move only on water or mixed cells. Aircraft may cross open water and board a ship.")],
  [t("Cõng và tách quân","Transport and disembarking"),
   t("Chọn hành khách, chạm quân cùng phe có viền vàng rồi chọn Cõng quân. Chạm nhóm để chọn quân di chuyển. Chọn quân chủ để đưa cả nhóm đi, chọn hành khách để tách. Quân nhẹ gồm Tư lệnh, Bộ binh và Dân quân. Xe tăng chở một quân nhẹ. Máy bay chở một Xe tăng và một quân nhẹ. Hải quân chở một máy bay cùng một Xe tăng hoặc một quân nhẹ. Mất quân chủ sẽ mất cả nhóm, trừ Tư lệnh trong Sở chỉ huy ở mọi chế độ.",
   "Select the passenger, tap a gold-rimmed ally and choose Embark. Tap the stack and select the carrier to move together or a passenger to disembark. A light unit is a commander, infantry or militia. A tank holds one light unit. A plane holds one tank and one light unit. A ship holds one plane plus either one tank or one light unit. Passengers are lost with the carrier, except a commander inside HQ in every mode.")],
  [t("Vòng cấm bay","Restricted airspace"),
   t("Không quân đi tối đa bốn ô theo tám hướng ở cả hai nửa bàn. Phòng không đứng độc lập tạo vùng tròn bán kính một ô, Tên lửa hai ô, tính cả tâm và biên. Nếu bất kỳ điểm nào trên đường đi sau khi rời ô xuất phát nằm trong vòng, máy bay và quân đi cùng bị loại tại điểm đầu tiên. Mục tiêu không mất máu. Đường đứt đỏ và dấu × báo trước nguy hiểm. Riêng ô cạnh ngang hoặc dọc Hải quân đối phương có thể gây đổi quân khi tấn công. Ván cũ giữ luật theo phiên bản đã lưu.",
   "Aircraft travel up to four steps in eight directions on either side. Independent enemy air guards cover a one-cell radius and missiles a two-cell radius including the centre and edge. The first covered point after departure eliminates the aircraft and passengers, even on a through flight. The target is unharmed. Red dashes and × warn of losses. Attacking a cell orthogonally adjacent to an enemy ship may also cost the plane in an exchange. Older saves keep their original rules.")],
  [t("Chiếu và chiếu hết","Check and checkmate"),
   t("Ở Cổ điển và Tối giản, không được tự để Tư lệnh bị chiếu hoặc để hai Tư lệnh đối mặt trên hàng hay cột trống. Khi có cảnh báo chiếu, hãy thoát, chắn hoặc bắt quân chiếu. Không còn nước giải chiếu là chiếu hết. Bắt hoặc chiếu hết Tư lệnh để thắng. Hòa khi lặp thế ba lần hoặc hết nước mà không bị chiếu.",
   "In Classic and Minimal, never expose your commander or leave both commanders facing on an open rank or file. Escape, block or capture the checking unit. If no escape exists it is checkmate. Capture or mate wins. Three repetitions or stalemate draw.")],
  [t("Phong Anh hùng","Hero honours"),
   t("Mọi quân đang chiếu đều được phong Anh hùng. Ngôi sao sáng khi còn chiếu, huy hiệu và đế vàng giữ đến hết ván. Trong Chiến thuật, quân được phong khi lần đầu làm Tư lệnh địch mất máu. Danh hiệu chỉ thay đổi ngoại hình, không tăng sức mạnh.",
   "Every checking piece becomes a hero. Its star pulses during check and the medal and gold base remain for the match. In Tactical a piece earns the title by damaging the enemy commander. Honours are cosmetic.")],
  [t("Chiến thuật","Tactical"),
   t("Mỗi lượt có tối đa ba lệnh cho ba quân khác nhau. Các quân tham gia cõng hoặc tách không được hành động thêm. Có thể kết thúc sớm sau một lệnh. Nhãn trên mục tiêu cho biết sát thương và máu còn lại. Che chắn giảm 1 hoặc 2 sát thương, tối thiểu vẫn mất 1 máu. Mục tiêu còn máu giữ ô. Không có chiếu. Tư lệnh hết máu thì thua.",
   "Issue up to three orders to different units per turn. A carrier and units involved in a transfer cannot act again. End early after one order. Labels show damage and remaining HP. Cover reduces damage by 1 or 2, to a minimum of 1. Survivors retain their cell. There is no check. Lose your commander and you lose the match.")],
  [t("Đội hình Tối giản","Minimal formation"),
   t("Mỗi phe có 13 quân, đủ 11 loại. Đỏ đặt Tư lệnh g1, hai Sở chỉ huy f2 và h2, máy bay g2. Hải quân b3, Pháo binh d3, Phòng không g3, Tên lửa i3. Hai Xe tăng e4 và i4, Công binh f5, Dân quân g5, Bộ binh h5. Xanh phản chiếu qua sông. Áp dụng cách đi và điều kiện thắng Cổ điển.",
   "Each side fields all 11 types in 13 pieces. Red has the commander on g1, headquarters f2 and h2, aircraft g2, ship b3, artillery d3, air guard g3, missile i3, tanks e4 and i4, engineer f5, militia g5 and infantry h5. Blue mirrors this across the river. Classic movement and victory rules apply.")],
  [t("Không chiến","Air duel"),
   t("Khi máy bay hạ máy bay đối phương, phải tiến vào ô vừa chiếm. Không có lệnh thả bom rồi quay về trong không chiến. Nếu mục tiêu còn máu, cả hai giữ vị trí. Vòng cấm vẫn chặn chuyến bay.",
     "A plane must occupy a defeated enemy plane’s cell. Bomb and return is unavailable in air duels. Both stay if the defender survives. Flight exclusion zones still apply.")],
  [t("Tàu đấu tàu","Ship duel"),
   t("Hạ tàu địch phải chiếm ô, kể cả ngoài khơi. Với quân khác ngoài biển a, b, có thể giữ vị trí. Tàu không vượt đá ngầm hay tàu chắn đường.",
     "Always occupy a sunk ship’s cell, even offshore. Against another unit at sea on files a and b you may stay. Reefs and intervening ships still block movement.")],
  [t("Đổ bộ ven biển","Coastal attack"),
   t("Hải quân hạ quân ở bờ biển c phải tiến vào. Với mục tiêu trên đất liền, tàu bắn tại chỗ trong tầm ba ô. Ô vừa chiếm có thể mở tầm nhìn cho quân khác.",
     "Ships must occupy coastal file c on a kill. Fire inland from up to three cells away without moving. Occupying a new cell may reveal targets for allies.")],
  [t("Pháo vượt quân chắn","Artillery over a screen"),
   t("Pháo binh có thể bắn vượt quân chắn. Hạ mục tiêu trên đất, kể cả bờ biển c, phải thế chỗ. Được bắn tại chỗ vào biển a, b, cửa sông d6–e7 và các ô cầu f6–f7, h6–h7. Không được nhảy qua quân khi đi đến ô trống.",
     "Artillery fires over pieces and occupies land kills including file c. Stationary fire is allowed at sea on a and b, the d6–e7 estuary and bridge cells f6–f7 and h6–h7. Empty moves cannot jump pieces.")],
  [t("Phá Sở chỉ huy","Breaking HQ"),
   t("Phá Sở chỉ huy trước khi chiếu hoặc bắt Tư lệnh trú trong đó. Khi đồn sập, Tư lệnh giữ nguyên máu và ở lại, quân phá đồn không tiến vào. Trong Chiến thuật, hãy dành thêm lệnh để đánh tiếp.",
     "Break the HQ before checking or capturing its commander. The commander stays unharmed and the attacker does not advance. In Tactical, reserve follow-up orders to finish the attack.")],
  [t("Bắn vào cửa sông","River fire"),
   t("Pháo ở d4 có thể bắn qua d5 và giữ vị trí khi hạ mục tiêu ở d7. Thử lại bài này để phân biệt với một đòn đánh lên đất liền.",
     "Artillery at d4 can shoot over d5 and stay when it defeats a target at the river mouth on d7. Compare this with a land capture.")]
];
let filmURL,filmRequest;
function stopFilm(){
  filmRequest?.abort();
  if(filmURL) URL.revokeObjectURL(filmURL);
  filmURL=null;
}
async function film(index,play=false){
  stopFilm();
  const video=$("#lesson-video");
  if(!video)return;
  filmRequest=new AbortController();
  try {
    // The offline Android asset handler does not implement HTTP Range.
    const r=await fetch("academy/"+index+".webm",{signal:filmRequest.signal});
    if(!r.ok)throw Error(r.status);
    const blob=await r.blob();
    if(!video.isConnected)return;
    video.onerror=()=>{if(video.isConnected)toast(t("Trình duyệt không phát được video này.","Video playback is unavailable."))};
    video.src=filmURL=URL.createObjectURL(new Blob([blob],{type:"video/webm"}));
    if(play)video.play().catch(()=>{});
  }catch(e){if(e.name!=="AbortError")toast(t("Không tải được video","Unable to load video"))}
}
function academy(index=0,play=false){
  stopFilm();
  const list=chapters(), [title,copy]=list[index];
  modal(t("Học viện chiến thuật","Tactical academy"),
    '<div class="academy"><nav>'+list.map(([name],i)=>btn(String(i+1).padStart(2,"0")+"　"+name,"academy("+i+",true)",i===index?"on":"")).join("")+
    btn(t("Sổ tay nâng cao","Advanced manual"),"fieldGuide()","on","book")+
    btn(t("11 mô hình và luật đi","11 models and moves"),"manual()","","cube")+'</nav>'+
    '<section><video controls muted playsinline id="lesson-video" poster="academy/'+index+'.jpg"></video>'+
    '<h3>'+title+'</h3><p>'+copy+'</p>'+(index===7?'<p>'+fieldNotes()+'</p>':'')+
    (index===4?'<div class="examples">'+[7,8,9].map(i=>'<figure><img alt="'+kinds()[i]+'" src="academy/unit-'+i+'.jpg"><figcaption>'+kinds()[i]+'</figcaption></figure>').join("")+'</div>':"")+
    '<div class="row">'+(index>=9?btn(t("Thực hành","Practice"),"study("+[40,41,42,43,35,4][index-9]+")"):btn(t("Luật từng quân","Unit rules"),"manual()"))+btn(t("Bài tiếp","Next"),"academy("+((index+1)%list.length)+",true)","primary","arrow")+'</div></section></div>',"school");
  const active=dialog.querySelector('.academy nav .on');
  if(active)active.parentElement.scrollTop=active.offsetTop-active.parentElement.offsetTop-active.parentElement.clientHeight/2;
  film(index,play);
}
