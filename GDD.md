# Lạc Hồng · Tài liệu thiết kế trò chơi

## VN-15-4 · Đi lại

Bản thử ngoại tuyến [VN-15-4](Releases/VN-15-4/) dành cho Android 0.15.4-preview (15004) và Windows x64. Đã kiểm tra hoàn tác trên WebView2 và Chrome giả lập cảm ứng, đồng bộ phòng IP trên Chrome và Edge. Chưa thử trên điện thoại thật. [Ảnh kiểm thử và mã SHA-256](QA/Undo/)

- Nhấn **Đi lại** trên thanh trên cùng hoặc trong menu tạm dừng. Trên máy tính có thể dùng **Ctrl+Z**. Mỗi lần lùi một lệnh, có thể lùi tiếp đến đầu ván.
- Đấu máy trả về ngay trước lệnh gần nhất của người chơi, bỏ cả phản hồi của AI. Khi cầm Xanh, người chơi không thể lùi nước khai cuộc của máy. Chờ máy đi xong và hoạt cảnh kết thúc trước khi lùi.
- Hai người cùng máy trả quyền đi cho người vừa ra lệnh. Trong Chiến thuật nâng cao, màn hình chuyển máy che bàn cờ khi đổi phe. **Kết thúc lượt** đi kèm lệnh trước đó nên không cần bấm hai lần.
- Ván tự lưu và nhật ký chỉ giữ nhánh hiện tại. Các ô lưu thủ công giữ nguyên. Trạng thái được khôi phục gồm quân cõng, máu, lượt, tầm nhìn, thời tiết, công trình, kỹ năng và số lần lặp thế.
- Huấn luyện và giải thế cờ cho phép lùi ngay ở màn hình kết quả, cập nhật lại gợi ý và giữ thành tích đã đạt. Ván đấu đã kết thúc, phòng IP, màn trình diễn học thuyết và chế độ xem lại không cho sửa lịch sử.

## VN-15-3 · HUD chiến trường

Cả bốn bộ luật dùng thanh lệnh dưới màn hình. Khi chọn quân, bạn thấy tên, tọa độ, máu nếu có và các lệnh hợp lệ. Nhấn giữ biểu tượng để đọc tác dụng. Mở ⓘ để xem địa hình, chỉ số và nội tại. Mức Vừa và Cao hiển thị chân dung 3D có chuyển động. Mức Thấp dùng ảnh tĩnh theo loại quân.

Trong **Chiến thuật nâng cao**, góc trên trái hiển thị thời tiết hiện tại và biểu tượng nhỏ cho vòng sau. Chạm vào để xem tầm bay, bùn và vùng ngập. Thời tiết đổi khi cả hai phe đã đi xong. Để thử **Đào hố cá nhân**, bật học thuyết Việt Nam rồi chọn Bộ binh trên đồng bằng khô.

Khi bỏ chọn, thực hiện lệnh hoặc xem hoạt cảnh, thanh kỹ năng tự ẩn. Khi xem lại và khi kiểm tra quân đối phương, người chơi chỉ xem thông tin. Thẻ mục tiêu thu gọn được. Nhật ký tôn trọng giới hạn tầm nhìn để tránh lộ vị trí trong sương mù.

Bản thử ngoại tuyến Android 0.15.3-preview (15003) và Windows x64 dùng chung WebGL. [Kiểm thử](QA/VN15-3/) gồm Windows WebView2, Android 15 giả lập, 17 bài huấn luyện, 33 thế cờ và hai bản ghi. Chưa đo hiệu năng trên điện thoại thật.

## VN-15B · Học thuyết của 11 quốc gia

[Thử 22 lệnh](http://127.0.0.1:8765/?review=15b) · [Video 6 quốc gia](QA/VN15B/Highlights.mp4) · [Tình huống thử](QA/VN15B/) · [Kiểm thử cân bằng sau cập nhật](QA/VN15B/RECHECK.md)

Trên Android, Windows hoặc WebGL, chọn **Chơi mới → Chiến thuật nâng cao → Học thuyết quốc gia → Thử 22 năng lực**. Chọn tên nội tại ◇ để đọc điều kiện, chọn I hoặc II để vào thế mẫu. Nhấn **Xem gần** rồi kích hoạt. Thao trường ghi lại dự báo theo tầm nhìn của phe ra lệnh trước khi đổi lượt. Sau hoạt cảnh, bảng kết quả nêu chỉ số thay đổi, kết quả lệnh thường nếu có và một cách khắc chế. Đổi nhánh mở thế mẫu riêng và giữ nguyên ván tự lưu. Các lệnh chia sẻ hồi chiêu 5 vòng. Hai bản cài chơi ngoại tuyến. Với WebGL trên máy, chạy `StartGame.bat` trước khi mở liên kết Thao trường.

**AI chuẩn bị thế cờ.** Dân quân Ấn Độ ưu tiên đồi có đường xuống chéo thông thoáng giúp tiến gần mục tiêu, kể cả khi phải đi qua một ô trung gian. Pháo binh Israel tìm vị trí kề công sự địch đã phát hiện gần mục tiêu hoặc quân phòng thủ. AI tính thời gian hồi lệnh và tránh đường có sát thương cảnh giới đã biết khi chuẩn bị. Giữ nguyên chỉ số, sát thương và các điều kiện dùng lệnh.

**Kiểm thử phát hành.** 29.996 ván AI hoàn tất, gồm 4.536 ván đối chiếu, 24.200 ván trên 100 bản đồ mới và 1.260 ván Thường, Khó bổ sung. Ở mức Dễ trên bản đồ mới, Ấn Độ đạt 48,9% và Israel 50,65% trong 2.000 ván khác quốc gia mỗi nước. Phá chốt vẫn hiếm. Anh đạt 46,2%, cần theo dõi thêm trước khi thay đổi chỉ số.

| Quốc gia | Nội tại | I · Chủ động | II · Dự phòng |
|---|---|---|---|
| Anh | Hải đăng mở thêm ô biển thứ tư dọc tàu trống ban đêm | Hải trình dài cho tàu trống đi 5 ô biển theo cột thông suốt | Quan sát bờ tăng một ô nhìn cho Phòng không cảnh giới, tối đa 4 |
| Pháp | Đo đạc trận địa cho Pháo trên đồi thấy ô thứ tư theo hàng và cột ban ngày | Pháo công thành trừ 7 độ bền vật cản kề còn từ 6 | Dọn vật cản trừ 4 độ bền bao cát, bụi hoặc móng kề bằng Công binh |
| Trung Quốc | Giữ đầu cầu giảm 1 sát thương cảnh giới đầu mỗi vòng khi Bộ binh dừng ở ô hỗn hợp không có che chắn | Vượt bãi lầy bỏ phí bùn hoặc ngập nông khi bơi 2 ô | Mở đường cho Công binh trống đi 2 ô thẳng trên đất bằng khô cùng bờ |
| Hàn Quốc | Trực đêm cho Phòng không cảnh giới trên đất bằng thấy 3 ô ban đêm | Phản pháo dùng Tên lửa bắn tại chỗ bỏ 1 che chắn của Pháo hoặc Tên lửa đang thấy | Hỏa điểm cộng 1 ô nhìn cho Pháo cảnh giới, tối đa 3 |
| Ấn Độ | Quan sát sườn giúp Dân quân trên đồi thấy ô thứ ba theo đường chéo ban đêm | Đường sườn núi đi chéo 2 ô từ đồi trên đất khô cùng bờ, không cắt góc núi | Qua hào bỏ phí hào xuất phát của Xe tăng trống, vẫn tính mọi phí tiếp theo |
| Israel | Xác định mục tiêu cho Tên lửa cảnh giới trên đất bằng thấy ô thứ ba theo hàng và cột ban ngày | Công kích sở chỉ huy dùng Tên lửa bắn tại chỗ với sức mạnh 5 trước che chắn | Phá chốt dùng Pháo kề công sự kiên cố trừ 6 độ bền |

Bản ghi v7 dùng 11 học thuyết. V6 tiếp tục giới hạn 5 nước. V5 là đối chứng tắt thẻ. Trường captureRevision độc lập với lựa chọn học thuyết. Không tăng tầm cấm bay hoặc tầm phản ứng khi cộng tầm nhìn. Lệnh phá chỉ tác động địa hình. Phá Sở chỉ huy bằng tên lửa vẫn bảo toàn Tư lệnh trong đồn.

Thao trường dựng từ 20 lịch sử AI và hai thế được đi theo kịch bản hợp lệ. Hai thế này cho xem Đường sườn núi và Phá chốt ngay cả khi AI không chọn. Tư thế, cử động thân tàu, nòng pháo, nhịp chạy và góc xoay được điều khiển trên mô hình hiện có. Hiệu ứng theo lệnh dùng sóng tàu và quét bờ, bụi phá vật cản, vệt bơi và bước chân, vòng ngắm, bụi đá, tín hiệu mục tiêu. Giọng ngắn được tổng hợp ngoại tuyến bằng eSpeak NG. Có thể tắt thoại và hiệu ứng độc lập.

## Luật thế chỗ và bảo vệ Tư lệnh · VN-15-3

Các ván mới dùng cùng luật bắt quân khi chơi với AI, hai người hoặc qua phòng IP. Trong Chiến thuật, chỉ tiến vào sau khi hạ mục tiêu và ô đã trống. Khi mục tiêu còn máu, cả hai giữ ô.

| Tình huống | Sau khi hạ mục tiêu |
|---|---|
| Máy bay đánh máy bay | Bắt buộc thế chỗ. Không thả bom rồi quay về. Vùng cấm vẫn có hiệu lực. |
| Pháo binh bắn trên đất, bờ biển c, cửa sông d6–e7 hoặc cầu còn nguyên | Thế chỗ, kể cả bắn vượt quân chắn hoặc tận dụng tầm cộng thêm. Đi đến ô trống vẫn phải có đường đi hợp lệ. |
| Pháo binh bắn ra biển a, b | Bắn tại chỗ. Đây là ngoại lệ duy nhất theo địa hình. Không thể chiếm ô cầu gãy. |
| Tàu đánh tàu hoặc hạ quân trên bờ c | Phải thế chỗ. Đá ngầm và tàu chắn vẫn cản đường. |
| Tàu đánh quân khác ngoài biển hoặc trên đất liền | Có thể giữ vị trí ngoài biển. Bắn vào đất liền trong tầm ba ô, tàu không lên đất. |
| Tư lệnh trong Sở chỉ huy | Phải phá đồn mới được chiếu hoặc bắt Tư lệnh. Không tràn sát thương. Tư lệnh ở lại ô đồn, quân phá đồn không tiến vào. Chiến thuật vẫn không có chiếu. |

Mở **Luật thế chỗ** ở góc phải menu chính hoặc trong **Luật và video**, **Huấn luyện** hoặc **Giải thế cờ**. Trong ván mới, mở menu trong trận để tra luật mà không rời bàn. Trận qua IP vẫn tiếp diễn. Khi chọn quân, bảng thông tin nhóm các ô theo kết quả dự kiến của đòn đánh. Bài huấn luyện 05 yêu cầu Pháo chiếm d7. Bài 09 dạy phá đồn để chiếu. Các thế 25–28 mở tầm quan sát sau khi thế chỗ. Các thế 29–32 lần lượt luyện pháo bắn ra biển, chiếm cửa sông, chiếm đầu cầu và tàu yểm trợ máy bay từ ngoài khơi. Thế 33 yêu cầu giữ trống b4 để tàu a3 chiếm bờ c5.

Ván mới ghi `captureRevision=2` trong dữ liệu lưu và ảnh chụp phòng. Bản ghi cũ thiếu trường này hoặc mang giá trị 1 giữ luật cũ đến hết ván. Chơi lại từ đầu sẽ dùng luật mới. Giữ nguyên mã tiến độ 0–43. Các mã 44–47 là thế phối hợp mới, mã 48 là bài phá đồn ở Cổ điển và mã 49 là thế 33 luyện phối hợp hai tàu. Kiểm thử hai loại sát thương, cấm lệnh đứng yên trái luật, HP sau khi phá đồn và trạng thái chiếu ngay khi lộ diện.

## VN-15-1 · Học thuyết quốc gia

Cập nhật sau VN-15A. Giữ tuyến sửa tối đa 4 khi thiếu ít nhất 3 độ bền hoặc tăng cả trần và độ bền hiện tại thêm 2 cho cầu, tường, bao cát và công sự nguyên vẹn chưa gia cố. Hai đầu cầu dùng chung mức gia cố. Không cộng dồn với bao cát 6 của Đức. Phá hủy xóa gia cố. Đổ bộ nhanh cho phép hai bước cùng hướng chéo trên đất bằng khô, cùng bờ, cả đường trống. Rời xe giữ hướng thẳng. AI Nhật Bản đánh giá đường tách khi ghép quân và chọn vị trí vận chuyển. Thông số Đức giữ nguyên. [Đối chiếu sau cân bằng](QA/VN15-1/).

Bật tùy chọn trong Chiến thuật nâng cao, đội hình đầy đủ khi đấu AI hoặc hai người trên máy. Các phe có thể cùng quốc gia. Chọn công khai trước khi sinh bản đồ. Ván v6 dùng năm nước bên dưới. Ván mới v7 bổ sung sáu nước trong bảng VN-15B đầu tài liệu. [Chi tiết năng lực](VN-15-REVIEW.md) · [Dữ liệu và tình huống review](QA/VN15A/).

| Quốc gia | Nội tại | Lệnh chính | Lệnh dự phòng |
|---|---|---|---|
| Việt Nam | Bám trụ trên cầu | Giữ tuyến, sửa tối đa 4 | Đào hố cá nhân |
| Hoa Kỳ | Máy bay nhìn đêm quang | Cửa sổ bay trong mưa | Tiền sát |
| Liên Xô | Giáp trước khi xe đủ máu | Đà tiến qua đồi | Kéo pháo qua bùn |
| Đức | Gia cố móng | Tuyến chắn 6 độ bền | Giữ chốt |
| Nhật Bản | Bám bờ | Đổ bộ nhanh | Rời xe |

Mỗi phe có một đồng hồ 5 vòng công khai. Dùng lệnh ở vòng R thì dùng lại ở vòng R+5. Một lần dùng chiếm một lệnh và khóa cả hai nhánh. Mỗi vòng có hai lượt, Đỏ rồi Xanh. Nội tại không phụ thuộc hồi chiêu. Thưởng đỡ đòn không cộng với che chắn. Các đơn vị tách vẫn khóa cả phương tiện và hành khách. Tên lửa, vùng cấm, sương mù và điều kiện thắng giữ luật gốc. Lệnh được nhận vẫn tiêu lượt dùng nếu bị chặn hoặc bị bắn rơi.

Bản ghi v6 lưu nhánh lệnh trong skill (0 thường, 1 chính, 2 dự phòng), tái tạo nội tại, hiệu lực, độ bền và hồi chiêu qua từng bước. Bản ghi cũ không có học thuyết. Animation ra hiệu, hiệu ứng hạt, huy hiệu, câu thoại theo quốc gia và thông báo dùng chung cho AI và người chơi. Thao trường dùng mười đoạn ván AI hợp lệ để xem từng lệnh. Đây là bản thử cân bằng, chưa bật trong phòng IP.

## VN-14 · Mốc phát hành

**VN-14 · WebGL và bản chơi thử ngoại tuyến cho Android, Windows x64**

[Gói VN-14](Releases/VN-14/) · [Video và kiểm thử WebGL](QA/VN14/)

Android dùng phiên bản 0.14.0-preview, mã 14000. Hai gói dùng chung bản Unity WebGL với 16 bài huấn luyện, 24 thế cờ và 10 chương sổ tay nâng cao.

Lạc Hồng là trò chơi Cờ Tư Lệnh 3D cho trình duyệt máy tính. Người chơi chỉ huy 19 quân trên bàn chiến thuật vùng sông nước, tìm đường bảo vệ Tư lệnh của mình và kết thúc trận bằng cách loại Tư lệnh đối phương. Mọi quyết định được giải bằng luật xác định. Quốc gia thay đổi tạo hình và lời thoại. Chế độ Tối giản dùng 13 quân mỗi bên.

## 1. Trải nghiệm mong muốn

- Người mới có thể chọn quân, hiểu vì sao một đích được phép và xem kết quả trước khi ra lệnh.
- Người chơi thường xuyên nhìn được tình thế từ xa. Khi phóng gần, mỗi vai trò có dáng, màu, bề mặt và chuyển động riêng.
- Ván tại máy có thể lưu và chuyển bằng JSON. Máy chủ lưu ván mạng trong SQLite và dựng lại từ chuỗi lệnh khi khởi động. Người chơi có thể xem lại trận đã kết thúc từ lịch sử trình duyệt.
- Lấy cảm hứng từ cách quay điện ảnh của dòng chiến thuật theo lượt. Toàn bộ quân và bối cảnh có thiết kế riêng. VN-06 ưu tiên sự liên tục giữa tay, đạo cụ và thân người, cùng phản hồi riêng theo loại quân và đối thủ.

## 2. Luồng chơi

Từ menu chính, người chơi tiếp tục ván, tạo trận, mở huấn luyện, giải thế cờ, vào phòng trưng bày, mở lịch sử hoặc đọc sổ tay. Cài đặt, âm thanh và toàn màn hình dùng được từ menu. Mặc định tiếng Việt, hỗ trợ tiếng Anh.

1. Chọn **Chơi mới** để đấu AI hoặc chơi cùng máy. Chọn **Chơi qua IP** để tạo phòng hoặc tham gia bằng mã. Chủ phòng chọn luật và hai quốc gia. Khi đấu AI, người chơi chọn thêm phe và độ khó.
2. Đỏ mở màn. Chọn quân của bên đang đi. Khi chọn nhóm, có thể chọn thành viên để tách.
3. Kiểm tra điểm đến, phân biệt di chuyển, cõng và bắt quân. Một số nước cho phép chọn giữa tiến vào và đứng tại chỗ.
4. Chạm ô để thực hiện lệnh ngay. Chỉ hỏi khi cõng hoặc chọn thành viên. Chọn cách bắt trên thanh hành động khi cần. Luật cập nhật trạng thái. Giao diện nhận dữ liệu lưu, diễn hoạt cảnh và trả quyền điều khiển.
5. Xử lý chiếu hoặc kết quả. Nếu ván còn tiếp tục, chuyển sang lệnh hoặc lượt kế. Từ kết quả, người chơi có thể xem lại, về menu hoặc chơi tiếp. Trận mạng cần tạo phòng mới khi muốn đấu lại.

## 3. Bàn cờ và luật

Bàn có 11 cột a–k, 12 hàng 1–12. Hai cột a, b là biển. Cột c và các điểm d6, e6, d7, e7 là vùng hỗn hợp. Sông giữa hàng 6 và 7, cầu tại cột f và h. Hai bên đối xứng theo hàng. Tọa độ lưu là chỉ số từ 0 tới 131. Biên dạng bờ đá, lá, mặt nước và cao độ hiển thị không thay đổi tọa độ hợp lệ.

| Quy tắc | Cổ điển | Chiến thuật |
|---|---|---|
| Lệnh | Một lệnh mỗi lượt | Tối đa ba quân khác nhau, được kết thúc sớm sau lệnh đầu |
| Kết quả tấn công | Loại quân trực tiếp | Trừ máu cố định, không có xác suất trúng |
| Tư lệnh | Bắt hoặc chiếu hết. Không tự đặt mình vào thế chiếu hoặc đối mặt trái luật | Hết máu là thua, không áp dụng chiếu |
| Nhóm | Cõng hoặc tách theo luật | Khóa những thành viên liên quan trong lượt |
| Hòa | Lặp thế ba lần hoặc hết nước hợp lệ ngoài thế chiếu | Lặp trạng thái ba lần hoặc hết hành động hợp lệ |

**Máu và sát thương** dùng chung cho tất cả quốc gia. Sát thương thực nhận bằng giá trị lớn hơn giữa 1 và sát thương gốc trừ mức che chắn của đích. Đích sống sót giữ nguyên vị trí. Nếu đích bị loại, quân đi chỉ tiến vào khi hành động và địa hình cho phép. Trong Chiến thuật cơ bản, các vị trí che chắn cấp 2 là e5, i5, e8, i8. Cấp 1 gồm d4, d9, g6, g7.

| Quân | Số lượng mỗi bên | Máu | Sát thương | Nhận diện mẫu Việt Nam |
|---|---:|---:|---:|---|
| Tư lệnh | 1 | 8 | 3 | Mũ kê-pi, cầu vai đỏ, huy hiệu vàng |
| Sở chỉ huy | 2 | 12 | 0 | Khối kiến trúc hai tầng, cờ và kính tối |
| Bộ binh | 2 | 5 | 3 | Mũ xanh ôm đầu, áo dã chiến, ba lô |
| Dân quân | 1 | 4 | 3 | Mũ rộng vành, khăn đỏ và áo nâu |
| Công binh | 2 | 5 | 3 | Mũ hổ phách, kính bảo hộ, giáp xanh sẫm |
| Xe tăng | 2 | 9 | 5 | Dáng thấp, đường viền vát và ngôi sao trên nóc |
| Pháo binh | 2 | 6 | 5 | Hình khối vươn cao theo đường chéo |
| Phòng không | 2 | 6 | 4 | Mặt lưới xanh lam dựng đứng |
| Tên lửa | 1 | 6 | 4 | Cặp khối nghiêng, viền cam |
| Không quân | 2 | 6 | 5 | Cánh tam giác, đuôi kép, hai đầu cánh đỏ |
| Hải quân | 2 | 10 | 5 | Thân thuôn, boong nhiều tầng và lan can |

Các bước đi, giới hạn đường chéo, địa hình, nhóm và tình huống đổi quân được xử lý tập trung tại [Rules.cs](Assets/Domain/Rules.cs). Chỉ số và tọa độ che chắn tại [Core.cs](Assets/Domain/Core.cs). [Bài luật](https://www.cotulenh.vn/kien-thuc/luat-choi-co-tu-lenh) và [hướng dẫn](https://www.cotulenh.vn/guide) là nguồn tham khảo của dự án. Luật chiến thuật là biến thể riêng. Chưa tính điểm chiếm căn cứ.

### VN-13 · Không kích rồi quay về

**Bắn tại chỗ** của Không quân khi đánh mục tiêu khác máy bay là một lượt bay khứ hồi, tính một lệnh. Trên bàn cờ, máy bay giữ ô xuất phát và không chiếm ô đích ngay cả khi hạ mục tiêu. Lệnh **Tiến vào** vẫn có thể chiếm ô sau khi hạ quân theo luật hiện hành.

1. Duyệt các ô trên đường thẳng hoặc chéo từ ô kế tiếp tới cả ô đích. Giữ giới hạn thời tiết, núi và tán cây của từng phiên bản. Trong luật hiện hành, Phòng không độc lập có vòng cấm bán kính 1 ô, Tên lửa độc lập có vòng cấm bán kính 2 ô.
2. Gặp vùng cấm thì máy bay rơi ở ô đầu tiên lọt vào vùng. Mục tiêu không mất máu. Đường đã biết nguy hiểm hiện dấu ×. Khi có sương mù, bản xem trước chỉ dùng dữ liệu bên ra lệnh thấy được. Trạng thái thật quyết định đánh chặn. Nguồn phòng thủ chưa lộ không hiện đường bắn từ vị trí bí mật.
3. Khi qua được vùng cấm, máy bay thả bom và gây sát thương một lần. Luật phản kích ở ô được bảo vệ vẫn áp dụng, chẳng hạn khi Hải quân bảo vệ ô bên cạnh. Máy bay bị phản kích sau khi thả bom vẫn gây sát thương. Máy bay sống sót quay đầu và đáp về ô cũ.
4. Vòng lượn là chuyển động trình diễn. Lượt về đi theo tuyến cũ, không sinh thêm ô đi, lượt cảnh giới hoặc sát thương. Tua nhanh, bỏ qua hoạt cảnh và tắt hiệu ứng giữ nguyên kết quả. Dùng lại lệnh và phiên bản bản ghi hiện có.

### VN-12 · Chiến thuật nâng cao · Bản ghi phiên bản 5

Chỉ ván nâng cao mới chọn bộ luật 5. AI, hai người và phòng IP dùng chung bộ sinh lệnh. Giữ điều kiện hạ Tư lệnh, giới hạn ba lệnh, sương mù và công trình của VN-11. Khi hai phần mô tả khác nhau, áp dụng phần của phiên bản ván đang chơi. Phiên bản 1–4 vẫn được đọc. Người chơi chỉ mở replay toàn bàn cho ván nâng cao phiên bản 4–5 đã kết thúc.

#### Tầm đi, đánh và nhìn

Quân chiến đấu mặt đất gồm Bộ binh, Dân quân, Công binh, Xe tăng, Pháo binh, Phòng không và Tên lửa. Thưởng tầm giữ nguyên các hướng đi đặc trưng. Phần đánh ngoài khả năng di chuyển dùng lệnh tại chỗ, trừ Pháo binh khi hạ mục tiêu trên đất. Ví dụ, Xe tăng trên đồi đi 2, đánh 3, thấy 4 vào ban ngày. Dưới hào, Xe tăng đi 1, đánh 3, thấy 3. Không cộng tầm cho Tư lệnh, Sở chỉ huy, Không quân hay Hải quân.

| Địa hình | Chi phí trên bộ | Tầm đánh | Tầm nhìn | Giảm sát thương |
|---|---|---:|---:|---:|
| Đồi | Thêm 1 khi đi vào hoặc đi qua | +1 | +1 | 1 |
| Hào, tên cũ là hố | Thêm 1 khi rời, vào hoặc đi qua | +1 | 0 | 2 |
| Bùn, ngập nông | Thêm 1 khi rời, vào hoặc đi qua | 0 | 0 | 0 |

Mỗi loại chi phí tính một lần trên đường đi. Bùn và ngập nông cùng nhóm. Giới hạn tối thiểu một bước vẫn phải tuân thủ vật cản, vị trí quân, biển và cầu. Ô ngập nông không trở thành đường cho tàu. Quyền bơi của Bộ binh vẫn riêng. Bảng chỉ số thể hiện mức xuất phát, các điểm chọn thể hiện mức thực tế theo hướng.

#### Cảnh giới

Một quân chiến đấu mặt đất đang ở trên bàn và còn quyền hành động có thể dùng một lệnh để cảnh giới, kể cả khi không có địch trong tầm. Vùng vàng dùng hướng đánh, giới hạn tầm nhìn của chính quân và trạng thái quan sát. Dấu ◎ đánh dấu quân đang chờ. Quân được cõng không tự kích hoạt.

Khi một quân đối phương di chuyển hoặc tiến vào ô sau khi bắt và dừng trong vùng, một quân cảnh giới đủ điều kiện tự phản ứng. Không phản ứng khi chỉ đi ngang, nhập nhóm hay vẫn đang ẩn. Nếu chồng vùng, chọn quân đủ điều kiện có ID nhỏ nhất. Mỗi lần dừng chỉ kích hoạt một quân. Trừ sức mạnh sau che chắn, tối thiểu một HP và tối đa số HP còn lại. Kiểm tra quân bị loại, nhóm được cõng và kết quả ngay trong lệnh gây phản ứng. Cảnh giới đã dùng hoặc đến đầu lượt của phe đặt sẽ hết hiệu lực. Dự báo chỉ dựa vào quân đã quan sát được. AI cũng dùng góc nhìn theo phe để đánh giá rủi ro và chọn Cảnh giới.

#### Đường bay và tán rừng

Máy bay vượt quân hai phe, đồi, hào và tán rừng. Núi chặn cả đường bay lẫn ô đích. Duy trì vùng cấm của các bản trước. Ô rừng không phải nơi đáp. Máy bay không cung cấp tầm nhìn vào rừng, không làm lộ quân ẩn ở ô cây kề và không thể đánh quân trong cây dù quân khác đã phát hiện. Lệnh phá rừng của Tên lửa áp dụng cả ô trống và ô có quân, trừ độ bền và cập nhật tầm nhìn. HP quân trên ô không đổi.

#### Chu kỳ môi trường

Mã bản đồ và số vòng quyết định thời tiết cho cả hai phe. Vòng ngày đêm giữ như VN-11. Quang, mây, sương cho tầm bay 4 ô, mưa 3 và bão 2. Sương thời tiết là hiệu ứng hình ảnh, độc lập với sương mù chiến trường. Hệ thống dự báo công khai cả vòng hiện tại và vòng tới.

Mưa tạo bùn, bão có thể thêm ngập nông gần sông. Một phần bùn có thể còn một vòng sau mưa. Các vùng ẩm phân bố đối xứng theo hàng trên đất trống và phế tích. Không thay thế loại địa hình gốc. Hiển thị trường độ ẩm theo địa hình đã biết để tránh lộ công trình. Hiệu ứng chuyển khoảng 3,6 giây, có phân cấp theo thiết lập đồ họa. Tắt hiệu ứng không thay đổi luật.

[Xem kiểm thử VN-12](QA/VN12.md)

### VN-11 · Chiến thuật nâng cao · Bản ghi phiên bản 4

Áp dụng mặc định cho ván Chiến thuật nâng cao mới với AI, hai người cùng máy và phòng IP. Vẫn dùng tối đa ba quân khác nhau mỗi lượt, cùng vị trí Sở chỉ huy và điều kiện thắng của VN-10. Ván cũ và ba bộ luật còn lại giữ hành vi trước đây.

#### Quan sát theo phe

Một vòng gồm một lượt Đỏ và một lượt Xanh. Ánh sáng lần lượt là bình minh, ban ngày, hoàng hôn và đêm khuya rồi lặp lại. Hai vòng cuối giảm một ô tầm nhìn, tối thiểu một ô. Hai phe chịu cùng điều kiện. Mưa và bão vẫn giảm tầm bay riêng. Nhạc nền ban đêm có thêm tiếng côn trùng.

Tầm nhìn tính bằng khoảng cách lớn hơn trong hai độ lệch hàng và cột. Mỗi phe thấy hợp các vùng của quân mình trên bàn. Quân đang được cõng không tạo vùng riêng.

| Quân | Ngày | Đêm |
|---|---:|---:|
| Không quân, Hải quân | 4 | 3 |
| Tư lệnh, Sở chỉ huy, Bộ binh, Xe tăng, Phòng không | 3 | 2 |
| Dân quân, Công binh, Pháo binh, Tên lửa | 2 | 1 |

Địa hình gốc công khai. Ngoài tầm nhìn, ô giữ loại địa hình và độ bền lần cuối quan sát. Cả hai đầu cầu là một công trình. Quân địch mất dấu để lại dấu hỏi trên ô cũ tối đa hai lượt phe, xóa khi quan sát lại ô hoặc thấy lại quân. Quy tắc ẩn trong rừng của VN-10 vẫn áp dụng. Dấu cũ chỉ cung cấp thông tin, không khóa ô.

Chỉ vẽ vùng cấm của quân đã phát hiện. Đường bay qua sương nhận cảnh báo chung về rủi ro. Máy chủ xử lý lệnh trên bàn đầy đủ và gửi trạng thái theo ghế, kể cả khi vào lại phòng. Xem lại cho phép đổi góc nhìn. Nhật ký đầy đủ chỉ có ở Toàn bàn. Bản lưu và replay đã kết thúc chứa dữ liệu để dựng lại mọi góc nhìn.

#### Xây, sửa và phá

Chọn quân, mở **Công trình**, chọn một trong tám ô kề rồi chọn lệnh. Mỗi thao tác tiêu tốn một lệnh của quân đó. Công binh xây trên đất trống hoặc đống đổ nát chưa có quân. Tối đa bốn vị trí do mỗi phe xây, tính cả nền dở dang và miễn tính cầu. Công trình bảo vệ quân của cả hai bên, không chặn di chuyển.

| Địa hình | Độ bền tối đa | Khi hết độ bền |
|---|---:|---|
| Bao cát, nền công sự, rừng | 4 | Đất trống |
| Hố | 5 | Đất trống |
| Tường | 6 | Đổ nát |
| Đồi, đá ngầm | 8 | Đất trống hoặc biển theo ô gốc |
| Công sự hoàn chỉnh | 8 | Đổ nát |
| Núi | 12 | Đồi có 8 điểm độ bền |
| Cầu, giàn giáo | 10, 4 | Đứt cầu |

Bao cát hoàn thành trong một lệnh và giảm 1 sát thương. Công sự cần dựng nền rồi hoàn thiện bằng lệnh tiếp theo của Công binh cùng phe, giảm 2 sát thương khi hoàn tất. Công binh sửa bao cát, công sự hoàn chỉnh, cầu hoặc tường thêm 2 điểm tới giới hạn. Cầu gãy chặn lối qua cầu đến khi dựng giàn giáo và hoàn thiện. Bộ binh vẫn được bơi theo luật của bộ quân.

Quân trên bàn trừ Tư lệnh và Sở chỉ huy có thể dùng một lệnh riêng để phá địa hình kề theo sức mạnh quân. Không trừ máu quân trên ô. Nước, đất nền và đổ nát không có độ bền. Sở chỉ huy là quân và tiếp tục dùng quy tắc 12 HP của VN-10.

#### AI và kiểm chứng

AI tính trên phần bàn quan sát được, ưu tiên mục tiêu đã thấy, tìm lại liên lạc và khám phá vùng khuất. AI giảm điểm cho bố trí từng gặp dù ánh sáng hay thời tiết đã đổi. Khi ván kéo dài và mất dấu Tư lệnh, AI tăng mức khám phá để bớt đi vòng. Quy tắc phân xử hòa giữ nguyên. [Kết quả kiểm thử và giới hạn mẫu](QA/VN11.md).

### VN-10 · Bản ghi phiên bản 3

Chế độ **Chiến thuật nâng cao** giữ 19 quân, 3 lệnh và hai Sở chỉ huy mỗi phe. Không có căn cứ trung lập hay điểm chiếm đóng. Hai chế độ Chiến thuật đều dùng đồn 12 HP. Khi mất đồn, Tư lệnh trú trong đồn giữ máu và chiếm ô cũ. Quân vừa phá đồn không tiến vào ô còn người. Bộ binh đi được trên biển và có thể bơi hai ô ngang dọc nếu hành trình có nước hoặc vượt sông, chỉ tới ô trống khi đi hai ô. Không áp dụng cho bắt quân, cõng và các chế độ khác.

Ván mới bổ sung vùng cấm bay Phòng không bán kính 1 theo [hướng dẫn cộng đồng](https://www.cotulenh.vn/guide), tính tâm và biên như Tên lửa bán kính 2. Hải quân vẫn theo luật đổi quân. Giữ đúng luật gốc cho bản ghi phiên bản 1, 2 và bài tập cũ.

Trong chế độ nâng cao, mỗi nửa bản đồ có 2 đồi, 1 núi, 1 hố, 2 bao cát, 1 tường, 2 rừng và 1 bãi đá ngầm. Tổng che chắn mỗi bên là 8. Kiểm tra kết nối đất và nước, tránh ô xuất quân và cầu. Đồi và rừng dừng bước, núi chặn đường bộ, đá ngầm chặn tàu. Đồi và bao cát giảm 1 sát thương, hố và tường giảm 2. Mỗi vòng Đỏ và Xanh dùng chung thời tiết. Quang 50%, mây 20%, mưa 20%, bão 10%. Tầm bay tương ứng là 4, 4, 3 và 2 ô. Dự báo có thể trùng thời tiết hiện tại. Mã tạo bản đồ và danh sách lệnh tái tạo địa hình cùng thời tiết khi xem lại.

Bộ binh, Dân quân và Công binh đứng riêng trong rừng tự ẩn nếu không có địch trong tám ô kề. Khi tấn công từ rừng, quân lộ đến đầu lượt kế của mình. Đi vào ô có quân ẩn tiêu tốn một lệnh phát hiện và không gây sát thương. Máy chọn lệnh từ trạng thái nhìn thấy. Trong phòng mạng, máy chủ chỉ gửi trạng thái của từng phe và hoạt cảnh công khai, mở lịch sử đầy đủ sau khi ván kết thúc. Khi chơi cùng máy, màn hình chuyển lượt và nhật ký rút gọn bảo vệ góc nhìn khi chơi. File lưu cục bộ vẫn chứa thông tin đầy đủ để tái tạo ván đấu.

### Quy ước lịch sử của VN-08

**Tối giản** dùng luật chiếu và cách kết thúc của Cổ điển. Hàng 1 có Tư lệnh g1. Hàng 2 có Sở chỉ huy f2 và h2, Không quân g2. Hàng 3 có Hải quân b3, Pháo binh d3, Phòng không g3, Tên lửa i3. Xe tăng đặt tại e4 và i4. Hàng 5 lần lượt có Công binh f5, Dân quân g5 và Bộ binh h5. Xanh phản chiếu qua sông.

**Đường bay** có tối đa bốn bước theo tám hướng. Xét lần lượt từng điểm sau điểm xuất phát. Tên lửa đối phương ngoài nhóm tạo vùng tròn gồm tâm và các điểm có dx² + dy² ≤ 4. Bay tới hoặc đi xuyên vùng làm mất máy bay và quân đi cùng ngay ở điểm đầu tiên bị phủ. Không gây sát thương lên mục tiêu và không tạo chiếu qua vùng. Dấu × báo mất quân. Vùng bảo vệ một bước ngang dọc của Phòng không và Hải quân vẫn gây đổi quân khi tấn công tại đó, không chặn ô ở xa. Bản ghi phiên bản 1 giữ giới hạn cũ. Ván mở bằng VN-08 dùng phiên bản 2 trên cả máy chủ và máy khách.

**Phong Anh hùng** diễn ra khi quân tạo thế chiếu, kể cả quân lộ đường chiếu sau khi một quân khác rời đi. Hai phe cùng thấy cảnh báo và nhật ký. Ngôi sao sáng trong thời gian chiếu. Chiến thuật phong cho quân gây sát thương trực tiếp lên Tư lệnh. Huy hiệu đi cùng mô hình đến hết ván, không thay đổi sức mạnh hay quy tắc hòa. Dựng lại danh hiệu từ lịch sử khi tải hoặc tua.

**Trình diễn** giữ toàn bàn khi Công binh mở phao, Tư lệnh vào Sở chỉ huy và khi qua sông. Tùy chọn cận cảnh áp dụng khi loại quân, kể cả máy bay rơi. Học viện có chín đoạn WebGL kèm phụ đề Việt và nội dung đọc Việt/Anh. Bảy bản nhạc nguyên gốc và 363 câu thoại tổng hợp chạy trên máy. Chọn ngôn ngữ giao diện không đổi giọng quốc gia.

## 4. Chế độ và tiến độ

- Đấu máy với ba mức Dễ, Thường, Khó. Tăng dần nỗ lực tìm kiếm và đánh giá thế cờ. Máy dùng cùng tập lệnh hợp lệ như người chơi. Xử lý chia theo khung hình.
- Hai người cùng máy luân phiên theo lượt.
- Hai người trên hai trình duyệt có thể chơi cả ba bộ luật qua LAN hoặc VPN riêng. Mỗi người điều khiển một phe và tự chọn góc máy.
- 17 bài hướng dẫn và 33 thế cờ có mục tiêu, gợi ý, làm lại và lưu thành tích.
- Lịch sử lưu chuỗi lệnh để dựng lại ván, tua từng bước và đổi góc nhìn. Ba ô lưu thủ công, lưu tự động, xuất nhập và tiến độ lưu tại trình duyệt.
- Phòng trưng bày tải từng bộ quốc gia. Chọn mẫu, xoay, nghiêng, phóng gần, xem hoạt cảnh hoặc đặt lại. Không ghi đè ván chơi.

### VN-14 · Học viện thực địa

Giữ nguyên mã tiến độ 0–7 cho huấn luyện và 8–19 cho thế một nước. Các bài thực địa 20–27 dạy bắn từ đồi và hào, đắp bao cát, sửa cầu, cảnh giới, phá rừng, bay qua quân và bơi. Mỗi bài yêu cầu đúng thao tác được chỉ dẫn, có thể thử lại ngay.

Các thế 28–39 là những vị trí Chiến thuật nâng cao soạn sẵn. Người chơi có tối đa ba lệnh trong một lượt Đỏ. Từng lệnh dùng cùng quy tắc sát thương, vùng cấm, công trình, địa hình và quan sát như trong trận. Gợi ý chỉ ra một chuỗi khả thi, không bắt người chơi làm theo. Chỉ thắng khi Tư lệnh Xanh bị loại. Hết lượt mà mục tiêu còn sống thì hiện hướng dẫn và nút thử lại. Tiến độ lưu riêng trên thiết bị, không ghi đè ván đang chơi.

Mười chương sổ tay có sơ đồ, ví dụ và liên kết tới bài thực hành. [Học thuyết quốc gia](TACTICS-ROADMAP.md) là hướng nghiên cứu sau VN-14. Quốc gia vẫn chỉ thay đổi hình ảnh và giọng nói.

## 5. Mỹ thuật, âm thanh và camera

### VN-14 · Lửa, sương và mưa

- Dùng dữ liệu trên lưới hiệu ứng có sẵn. Lửa sáng nhanh, chuyển sang khói, tàn lửa và bụi hoặc hơi nước. Mặt đất, quân và nước nhận ánh sáng cục bộ theo khoảng cách. Lớp cháy nổ chỉ áp dụng cho mục tiêu không phải người.
- Trong Chiến thuật nâng cao, mưa thay đổi hướng và độ dài theo gió, gợn nước xuất hiện tại điểm rơi. Chớp đồng bộ với độ sáng mặt nước và bề mặt ướt. Đây là hiệu ứng môi trường, không chỉ ra mục tiêu hoặc gây sát thương.
- Sương thời tiết thay đổi màu theo thời điểm và khoảng cách. Sương chiến thuật bám theo các ô quan sát của phe đang chơi, vẫn che thông tin khi tắt hiệu ứng. Mức Thấp dùng hiệu ứng gọn. Vừa và Cao dùng shader khói, lửa và ánh phản chiếu. Cao tăng mật độ tia lửa, bọt và sương sát đất.


![Bảng tạo hình mẫu](QA/vietnam-0.png)

Tỷ lệ nhân vật trưởng thành, vật liệu vải dệt, kim loại xước, kính, điểm nhấn đỏ vàng. Bốn nhân vật của mỗi quốc gia có Idle, Signal, Travel, Burst, Lob, Fall, Climb và Ride. Khi nghỉ, nhân vật chuyển trọng tâm, xoay đầu và thở. Cả bốn gương mặt có chuyển động mắt, lông mày, gò má, hàm và khóe môi. Kính Công binh được nâng lên trán. Cử chỉ nhận lệnh bắt đầu bằng ánh nhìn, sau đó giơ tay, gật đầu và thả lỏng. Tư lệnh mở bàn tay, Bộ binh khép ngón rõ nhất. Các ngón và đốt có độ trễ riêng. Chu kỳ đi bộ dài một giây. Vai và thân xoay theo nhịp bước. Hai bàn tay theo các điểm bám trên đạo cụ khi đi. Mỗi tư thế ngã được căn độ cao theo điểm thấp nhất của lưới đã biến dạng. Các mẫu còn lại dùng Scene. Ba mức hình học theo khoảng cách, mục tiêu tối đa 30.000 tam giác khi cận và 3.000 khi toàn bàn. Phần nền dùng đá rêu, tre, sỏi, đường đất và shader mặt nước. Phe được nhận diện qua đế và nhãn, độc lập màu áo.

**Quyết định camera đã duyệt** — Giữ góc nhìn khi di chuyển hoặc chỉ mất máu. Chỉ tự cắt cận cảnh khi có quân bị loại và người chơi đã bật camera điện ảnh. Phòng trưng bày là ngoại lệ do người chơi chủ động xem. Space bỏ qua hoạt cảnh. Cho phép tắt rung và tăng tốc.

- Người bị loại khụy gối và ngã ngửa, không máu me. Phương tiện bị loại có lửa, bụi, tia sáng và khói. Khi mất máu nhưng vẫn sống, quân phản ứng tại chỗ.
- Nhạc menu, nhạc trận và âm thanh nền có âm lượng riêng theo nhóm. Âm chọn, đi, hành động, trúng đòn và rời bàn có ba biến thể cho mỗi loại quân.

### VN-13-1 · Hướng đội hình và bộ quân quốc tế

**Tư thế nghỉ** dùng trục bàn cờ. Phe Đỏ ở hàng 1 nhìn theo +Z, phe Xanh ở hàng 12 nhìn theo −Z. Đây là hướng của phe kể cả khi vượt sông, xoay camera, đổi bên điều khiển, đổi chất lượng đồ họa hoặc tua lại. Khi thực hiện lệnh, quân vẫn có thể quay về đích. Hết hoạt cảnh, quân còn trên bàn trở về hướng nghỉ. Hành khách theo hướng phương tiện khi đã lên xe, tàu hoặc máy bay. Phòng trưng bày vẫn cho xoay mẫu tự do.

**Bộ mẫu** gồm 11 loại quân cho mỗi quốc gia. Ở mức Vừa và Cao, 10 quốc gia còn lại dùng 110 mẫu bổ sung, trong đó có 40 nhân vật, 60 phương tiện và 10 Sở chỉ huy. Các mẫu dùng chung bộ tên hoạt cảnh và điểm gắn hiệu ứng với Việt Nam. Hình dáng, trang phục, phù hiệu, màu sơn và chi tiết thiết bị thay đổi theo quốc gia. Khi ngã, Tư lệnh nghiêng đầu theo độ cao vành mũ để lưng và tay tiếp đất tự nhiên. Mức Thấp giữ mẫu ban đầu. Mỗi gói quốc gia chứa cả hai bộ để có thể chuyển ngay trong trận.

**Phạm vi** giữ nguyên luật, sức mạnh, đội hình xuất phát và định dạng ván lưu. Hướng nhìn chỉ phục vụ hình ảnh, không giới hạn góc đánh hoặc tầm quan sát.

[Ảnh và kiểm tra VN-13-1](QA/VN13-1/) · [Kết quả Unity nhập 110 mẫu](QA/VN13-1/unity.csv)

### VN-13 · Hình ảnh giao tranh

[Video kiểm tra trong Unity WebGL](QA/VN13/sortie.mp4) · [Bộ Việt Nam và các mức đồ họa](QA/VN13/README.md)

| Quân | Dấu hiệu nhận biết khi ra lệnh |
|---|---|
| Không quân | Cất cánh, nhả bom dưới thân, nghiêng cánh quay đầu. Khi bị chặn, thân máy bay xoáy xuống và bốc khói. |
| Nhân vật | Loạt ba viên có đầu sáng, vệt ngắn. Giữ động tác ném lựu đạn khi đánh phương tiện trên mẫu hỗ trợ. |
| Xe tăng | Đạn ngắn màu đồng đi gần thẳng, thân xe giật lùi. |
| Pháo binh | Đạn vỏ sẫm, mũi sáng theo đường vòng cung cao, khói tan dọc quỹ đạo. |
| Tên lửa | Thân sáng, mũi đỏ, cánh đuôi, lửa phụt và vệt khói. |
| Phòng không | Ba vòng sóng xanh lan theo hướng bắn. Đây là tín hiệu hình ảnh, không gây sát thương diện rộng. |

Trong trận, giữ góc nhìn toàn bàn trừ khi có quân bị loại và người chơi bật camera điện ảnh. Phòng trưng bày dùng góc cận để duyệt chi tiết. Hệ thống ghép đường đạn, vòng sóng và khói trên cùng lưới hiệu ứng động. Mức Thấp giảm số cạnh và số hạt. Từ VN-13-1, Vừa và Cao dùng bộ nâng cấp cho cả 11 quốc gia.

### Nhận diện quân trên bàn

Tên đầy đủ xuất hiện khi chọn quân, kể cả khi xem quân đối phương. Bàn cờ mặc định dùng màu đế và hình dáng để phân biệt. Nhật ký ghi tên đầy đủ. Nhóm quân có số hành khách và danh sách thành viên trong bảng thông tin.

## 6. Phòng hai người qua IP

StartVPN sử dụng tsnet cho kết nối Internet trong mạng riêng. Khi khởi động theo cách này, máy chủ chỉ lắng nghe trên loopback, tsnet nhận kết nối từ IP VPN. Trước khi có IP VPN, thao tác tạo hoặc vào phòng bị khóa. StartLAN là tùy chọn riêng cho mạng nội bộ tin cậy.

Phòng có hai ghế Đỏ và Xanh. Người tạo chọn luật và hai quốc gia. Máy chủ C# giữ trạng thái đang chơi trong bộ nhớ và xử lý từng lệnh bằng cùng lớp Match và BoardRules với Unity. Mỗi tab nhận khóa ghế riêng. Máy chủ kiểm tra khóa, lượt, số lệnh đã ghi và tính hợp lệ trước khi thay đổi trạng thái. Trình duyệt nhận lệnh theo thứ tự, tự phát hoạt cảnh và điều khiển camera riêng. Tải lại tab sẽ khôi phục từ bản ghi trên máy chủ qua nút Trở lại phòng.

Menu trong trận mạng không dừng trận. Được đầu hàng trong lượt của mình. Bản ghi hoàn tất vào lịch sử cục bộ, giữ nguyên ô tự lưu của trận tại máy. Phòng hết hạn sau 30 phút không có bên nào liên lạc kể cả thời gian máy chủ ngừng chạy.

### Triển khai trên VPS

Trên VPS Ubuntu ARM64 tại Oracle Cloud, Tailscale Serve tiếp nhận HTTPS tại tên MagicDNS đầy đủ. Docker dùng mạng của máy chủ Linux. Kestrel chỉ lắng nghe trên 127.0.0.1 cổng 8766. Máy chủ kiểm tra Host và Origin, tạo link mời từ tên đã cấu hình. VPN nằm trên VPS, tách khỏi chương trình tsnet dùng cho Windows.

Mỗi cơ sở dữ liệu phục vụ một tiến trình Rooms. Máy chủ ghi thay đổi ghế, nước đi và đầu hàng vào SQLite trước khi trả kết quả. Cơ sở dữ liệu chứa mã băm của khóa ghế. Máy chủ ghi thời điểm liên lạc tối đa mỗi 15 giây khi chỉ đồng bộ. Nếu tiến trình bị ngắt, thời điểm cuối có thể lệch đến 15 giây. Khi khởi động, máy chủ bỏ phòng hết hạn và phát lại các lệnh theo luật hiện hành. Khi lỗi ghi lệnh, máy chủ ngừng phục vụ để tránh xác nhận nước chưa lưu.

### Vòng đời phòng

| Trạng thái | Hành vi |
|---|---|
| Chờ khách | Chủ phòng nhận mã 8 ký tự và link mời. Người đầu tiên vào bằng mã nhận ghế Xanh. Chủ phòng có thể hủy khi ghế còn trống. |
| Đang chơi | Máy chủ từ chối ghế thứ ba, khóa sai, sai lượt, lệnh trùng hoặc nước trái luật. Chỉ phát hoạt cảnh khi máy chủ chấp nhận lệnh. |
| Mất liên lạc | Sau 20 giây không nhận cập nhật từ đối phương, giao diện báo mất kết nối. Ghế vẫn được giữ. Không tự xử thua. |
| Trở lại | Trình duyệt dùng khóa ghế trong sessionStorage của cùng tab và địa chỉ để nhận lại cấu hình cùng chuỗi lệnh. Đóng tab có thể mất khóa. |
| Kết thúc | Mỗi bên nhận kết quả và lưu bản ghi vào lịch sử. Phòng không tự chuyển thành trận mới. |

Máy chủ giữ tối đa 32 phòng và nhận tối đa 4.000 lệnh mỗi ván. Đây là giới hạn kỹ thuật. Luật thắng, thua và hòa vẫn do lõi C# quyết định. Mã phòng cấp ghế còn trống. Quyền tải WebGL phụ thuộc vào quyền truy cập máy chủ.

## 7. Kỹ thuật và điều kiện duyệt

| Thành phần | Trách nhiệm |
|---|---|
| [Assets/Domain](Assets/Domain) | Tính nước hợp lệ, sát thương, kết quả, AI và dựng lại ván từ bản ghi. |
| [Unity](Assets/Commander.cs) và [Web](Web/game.js) | Dựng bàn 3D, điều khiển camera, phát hoạt cảnh, hiển thị lệnh và lưu tại trình duyệt. |
| [Máy khách phòng](Web/online.js) và [máy chủ](Rooms/Program.cs) | Gửi lệnh theo thứ tự, xác thực ghế, kiểm tra bằng luật chung và khôi phục trạng thái. |
| [PrivateVPN](PrivateVPN/main.go) | Nhận kết nối từ mạng Tailscale và chuyển đến máy chủ cục bộ. Trang đăng nhập chỉ dành cho máy chủ. |

### Phạm vi kiểm thử

- [GitHub Actions trên ARM64](https://github.com/TrungTHTR/lac-hong-tactics/actions/runs/49125888312) đã chạy Docker Compose và kiểm tra phục hồi sau hai lần thay container với cùng volume SQLite. Kiểm thử dùng tên MagicDNS mô phỏng. Cần xác minh đường truyền qua Tailscale và HTTPS trên VPS thật.

- Đã chạy 100 trận AI tự đấu cho mỗi bộ luật. Cả 200 trận đều kết thúc.
- Đã kiểm tra Chrome và Edge trên cùng một máy qua IP LAN với cả ba bộ luật, gồm vào phòng, đồng bộ nước đi, tải lại tab, từ chối lệnh không hợp lệ và đầu hàng.
- Đã kiểm tra máy chủ VPN chặn tạo phòng trước khi đăng nhập. Cần xác minh thêm một trận qua VPN trên hai máy ở hai mạng khác nhau, gồm kết nối lại sau gián đoạn và đối chiếu kết quả hai bên.

### Kết xuất và hiệu năng

Unity 6000.3.30f1, URP, WebGL 2. Giao diện HTML điều khiển Unity qua thông điệp. Lõi C# tách khỏi hiển thị và có kiểm thử .NET. Mô hình Blender 5.3 xuất FBX, tài nguyên quốc gia đi theo AssetBundle. Máy chủ nội bộ phục vụ gzip. Mục tiêu 60 FPS tại 1080p trên GTX 1060 và lõi tải ban đầu dưới 40 MB nén. Xem [biên bản QA](QA/README.md) để biết phạm vi đã đo.

Phòng trưng bày có chế độ Chân dung cho 44 nhân vật. Chế độ Bàn tay theo cổ tay, Nhận lệnh phát vòng cử chỉ riêng trong phòng trưng bày. Các chuyển động chuyển tiếp bằng hòa trộn. Vạt áo chuyển theo hông và ngực. Xương vai, nếp khuỷu tay và gấu quần giúp vải co giãn theo tư thế. Bóng tiếp xúc được lưu trong kênh alpha của màu đỉnh. Trong trận, mặc định quan sát toàn bàn và chuyển cận khi có quân bị loại. Mỗi mẫu có hai lớp UV. DongSon chứa bảng vật liệu và bốn vùng màu da riêng. Weathering điều khiển màu lớp sơn, độ gồ và vết tróc trong shader Brocade. Các lớp bề mặt này chỉ ảnh hưởng đồ họa.

VN-06 nâng cấp bốn nhân vật và sáu phương tiện Việt Nam. Sở chỉ huy giữ tạo hình cũ. Đạo cụ súng trường hư cấu màu gỗ và kim loại dùng chung hai điểm bám động. Nhân vật có thể thả một tay khi nhận lệnh hoặc ném rồi trở lại tư thế nghỉ. Tóc là các lọn lưới thuôn dưới vành mũ. Nếp vải biến dạng theo xương khuỷu tay và cổ chân.

Các phương tiện chạy chu kỳ sáu giây. Phòng không có mặt quay tròn. Tên lửa nâng hạ theo nhịp có đoạn nghỉ. Xe có hơi khói, tàu có chuyển động đung đưa và khói phía sau cột buồm. Máy bay có hai luồng khí và một vòng lượn tùy chọn dài 6,4 giây trong phòng trưng bày. Hiệu ứng chỉ mang tính hình ảnh, không đổi luật hay chế độ máy quay trong trận.

Duyệt tỷ lệ, độ rõ, nhận diện, chuyển động và hiệu năng trước khi sản xuất tiếp. Ghi phản hồi tại [NOTES.md](NOTES.md). Bộ mẫu VN-13-1 đã được duyệt cho 10 quốc gia còn lại. Ghép trận công khai, tài khoản game, xếp hạng và chiến dịch nằm ngoài phạm vi bản này.

## VN-07 · Phân biệt bằng đường nét

Lấy mốc VN-06 làm đối chứng trong phòng duyệt. Có thể so sánh cùng loại quân giữa hai quốc gia, hai phiên bản hoặc xem toàn bộ 11 mẫu cùng góc. Người chơi vẫn điều khiển quân bằng các quy tắc cũ.

44 nhân vật là những chân dung hư cấu. Mỗi vai có thay đổi về đường cằm, hốc mắt, sống mũi, độ rộng miệng, tuổi, râu và chi tiết da. Mũ có vành, kính, chụp tai hoặc vải gấp tùy bộ. Những lựa chọn này phục vụ nhận diện nhân vật trong trò chơi, không đại diện diện mạo dân cư.

Mỗi họ xe có tỉ lệ thân trên, vòm bánh, tấm ốp, đèn và hành lý khác nhau. Máy bay đổi đường bao cánh, mảng màu và dáng đuôi. Tàu thay đổi phần nổi hai bên, buồng lái, cầu dẫn và cột. Mẫu Sở chỉ huy, luật, thời lượng diễn hoạt và âm thanh giữ theo VN-06.

## Nền tảng VN-06

Mỗi bộ có 4 nhân vật, 6 phương tiện và 1 Sở chỉ huy. Mỗi mẫu có nguồn Blender và FBX riêng. Mọi bộ dùng chung khung xương và nhịp diễn theo loại quân VN-06 để giữ điểm tiếp xúc, thời gian báo hiệu và hiệu ứng tương ứng. Diện mạo nhân vật hư cấu được phối theo từng bộ bằng cách thay đổi đường hàm, gò má, sống mũi, chân mày, tóc, dáng mũ, viền áo, phụ kiện và đạo cụ. Xe thay đổi tỷ lệ thân, tấm ốp và hành lý. Máy bay thay đổi hình cánh. Tàu thay đổi độ mở boong và cụm trang trí hai bên.

Mỗi gói bổ sung một bảng vật liệu Livery.png 2048 × 2048, họa tiết vải, màu sơn và phù hiệu cách điệu. Hình khối không mô phỏng một khí tài lịch sử cụ thể. Khi ghép, tách quân hoặc tua lại, hành khách giữ diện mạo cùng phe. Điểm số, địa hình, máu, tầm đi và sát thương không phụ thuộc quốc gia.

## Diễn hoạt khi ăn quân ở VN-06

| Chủ thể | Đối phương | Hình ảnh |
|---|---|---|
| Tư lệnh, Bộ binh, Dân quân, Công binh | Quân người | Burst với ba nhịp sáng và vệt đạn. Nếu bị loại, nhân vật ngã không máu |
| Bốn nhân vật trên | Quân còn lại | Lob với động tác ném, vật thể phát sáng bay theo cung rồi nổ |
| Xe tăng và Pháo binh | Theo luật | Thân xe nhún theo hai biên độ riêng, chớp sáng và bụi |
| Phòng không, Tên lửa và Không quân | Theo luật | Vệt khí và ánh sáng theo chuyển động từng mẫu |
| Hải quân | Theo luật | Lắc thân tàu, bọt nước và hiệu ứng trên boong |

Unity lấy kết quả từ luật trước khi diễn hoạt. Mốc âm thanh hành động theo nhịp clip, mốc bị loại theo phản ứng của đối phương. Bỏ qua hoạt cảnh vẫn giữ kết quả ván. Phòng trưng bày cho chọn mục tiêu giả lập và dùng chung phần trình diễn với trận đấu. Các lựa chọn này không mở thêm nước đi hợp lệ.

## Vận chuyển trong VN-06

Đội hình trên bàn biểu diễn chính các quân đang đi cùng. Vị trí và chủng loại do dữ liệu ván quyết định. Lớp hình ảnh không thêm nước đi hoặc thay đổi sức chứa.

| Quân chở | Vị trí hiển thị | Sức chứa theo luật |
|---|---|---|
| Xe tăng | Ghế với bậc lên xuống ở sườn xe | Một quân nhẹ |
| Máy bay | Khoang treo mở, sàn và ghế tách nhau | Một xe tăng và một quân nhẹ |
| Hải quân | Hai sàn hai bên thân tàu | Một máy bay và một trong hai loại xe tăng hoặc quân nhẹ |

Quân nhẹ trong bảng gồm Tư lệnh, Bộ binh và Dân quân. Không cõng lồng nhiều tầng. Công binh và Sở chỉ huy vẫn dùng cách hiển thị cũ cho khả năng cõng riêng.

Blender tạo chuyển động Climb dài 40 khoảng khung và Ride dài 72 khoảng khung ở 24 FPS. Unity hòa trộn bước đi vào tư thế leo, phát ngược khi tách và gắn mô hình theo hệ tọa độ của phương tiện. Xe và máy bay thu nhỏ khi lên sàn để người xem nhận ra đội hình ở góc xa. Hành khách ngừng phát khói khi đã ổn định. Góc máy trong trận chỉ đổi tự động khi có quân bị loại và đã bật điện ảnh. Phòng trưng bày cho phép quan sát cận cảnh theo yêu cầu.
