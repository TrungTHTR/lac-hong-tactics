# Lạc Hồng · Cờ Tư Lệnh 3D

Bản tải gần nhất · **VN-15-4 · Bản thử nghiệm Android, Windows x64 và WebGL** · [Xem hoạt cảnh chiến đấu](QA/VN13/sortie.mp4) · [Duyệt bộ Việt Nam](QA/VN13/) · [Thiết kế trò chơi](GDD.md) · [Ghi chú duyệt](NOTES.md) · [Kiểm thử VN-12](QA/VN12.md)

Chỉ huy 19 quân trên bàn cờ 11 × 12 hoặc thử đội hình **Tối giản** với 13 quân. Chọn **Cổ điển** để chơi từng nước hoặc **Chiến thuật** để điều khiển tối đa ba quân mỗi lượt với máu và vật che chắn. Game có 11 quốc gia, 121 mẫu quân, ba mức AI, 17 bài huấn luyện, 33 thế cờ và 22 tình huống học thuyết trong VN-15-4.

## VN-15-4 · Đi lại

Nhấn **Đi lại** trên thanh công cụ, mở menu tạm dừng hoặc nhấn **Ctrl+Z**. Khi đấu máy, chờ AI đi xong để quay về trước lệnh gần nhất của bạn. Trong Chiến thuật, mỗi lần nhấn chỉ lùi một lệnh của bạn. Có thể lùi nhiều lần.

Ván tự lưu cập nhật theo thế cờ mới. Các ô lưu thủ công vẫn giữ nguyên. Bạn cũng có thể thử lại từng nước trong huấn luyện và giải thế cờ. Đi lại bị khóa khi chơi qua IP, xem lại hoặc khi ván đấu đã kết thúc.

[Tải APK và Windows ZIP](#phiên-bản-và-tải-bản-chơi-thử) · [Giao diện cảm ứng](QA/Undo/touch.jpg) · [Windows](QA/Undo/windows-hud.jpg) · [SHA-256](QA/Undo/checksums.json)

## VN-15-3 · HUD chiến trường

Cả bốn bộ luật dùng thanh lệnh dưới màn hình. Khi chọn quân, bạn thấy tên, tọa độ, máu nếu có và các lệnh hợp lệ. Nhấn giữ biểu tượng để đọc tác dụng. Mở ⓘ để xem địa hình, chỉ số và nội tại. Mức Vừa và Cao hiển thị chân dung 3D có chuyển động. Mức Thấp dùng ảnh tĩnh theo loại quân.

Trong **Chiến thuật nâng cao**, góc trên trái hiển thị thời tiết hiện tại và biểu tượng nhỏ cho vòng sau. Chạm vào để xem tầm bay, bùn và vùng ngập. Thời tiết đổi khi cả hai phe đã đi xong. Để thử **Đào hố cá nhân**, bật học thuyết Việt Nam rồi chọn Bộ binh trên đồng bằng khô.

[Tải APK và Windows ZIP](#phiên-bản-và-tải-bản-chơi-thử) · [Ảnh Android](QA/VN15-3/android-unit.png) · [Kiểm thử](QA/VN15-3/) · [SHA-256](QA/VN15-3/checksums.json)

![Bộ binh Việt Nam trên Windows](QA/VN15-3/windows-hud.jpg)

## VN-15B · Học thuyết của 11 quốc gia

[Thử 22 lệnh](http://127.0.0.1:8765/?review=15b) · [Video 6 quốc gia](QA/VN15B/Highlights.mp4) · [Tình huống thử](QA/VN15B/) · [Kiểm thử cân bằng sau cập nhật](QA/VN15B/RECHECK.md)

Trên Android, Windows hoặc WebGL, chọn **Chơi mới → Chiến thuật nâng cao → Học thuyết quốc gia → Thử 22 năng lực**. Chọn tên nội tại ◇ để đọc điều kiện, chọn I hoặc II để vào thế mẫu. Nhấn **Xem gần** rồi kích hoạt. [Bảng kết quả](QA/VN15B/debrief-5.jpg) so sánh hiệu quả với lệnh thường khi có thể, gợi ý khắc chế và cho phép chuyển sang nhánh kia. Các lệnh chia sẻ hồi chiêu 5 vòng. Hai bản cài chơi ngoại tuyến. Với WebGL trên máy, chạy `StartGame.bat` trước khi mở liên kết Thao trường.

**AI chuẩn bị thế cờ.** Dân quân Ấn Độ ưu tiên đồi có đường xuống chéo thông thoáng giúp tiến gần mục tiêu, kể cả khi phải đi qua một ô trung gian. Pháo binh Israel tìm vị trí kề công sự địch đã phát hiện gần mục tiêu hoặc quân phòng thủ. AI tính thời gian hồi lệnh và tránh đường có sát thương cảnh giới đã biết khi chuẩn bị. Giữ nguyên chỉ số, sát thương và các điều kiện dùng lệnh.

**Kiểm thử phát hành.** 29.996 ván AI hoàn tất, gồm 4.536 ván đối chiếu, 24.200 ván trên 100 bản đồ mới và 1.260 ván Thường, Khó bổ sung. Ở mức Dễ trên bản đồ mới, Ấn Độ đạt 48,9% và Israel 50,65% trong 2.000 ván khác quốc gia mỗi nước. Phá chốt vẫn hiếm. Anh đạt 46,2%, cần theo dõi thêm trước khi thay đổi chỉ số.

## Luật thế chỗ và bảo vệ Tư lệnh · VN-15-3

VN-15-3 áp dụng luật dưới đây cho mọi ván mới trên Android, Windows và WebGL. Các gói tải VN-15B và ván đã lưu trước đó vẫn áp dụng luật tại thời điểm phát hành.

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

## Năm học thuyết đầu tiên từ VN-15-1

[Kết quả sau điều chỉnh](QA/VN15-1/) · [Ảnh và số liệu gốc](QA/VN15A/) · [Thiết kế](VN-15-REVIEW.md)

Chọn **Chơi mới → Chiến thuật nâng cao → Học thuyết quốc gia** khi đấu máy hoặc chơi hai người cùng máy. Chọn hai trong 11 quốc gia hoặc cùng một quốc gia cho cả hai phe. Chạm đồng hồ hai phe để so sánh. Chọn quân có lệnh đặc biệt rồi chạm ✦ để xem ô hợp lệ. Chạm lại để hủy. Năng lực chính và dự phòng cùng hồi sau 5 vòng. Thao trường có 20 tình huống từ ván AI và hai thế dựng theo luật. Thử lệnh tại đây vẫn giữ nguyên ván tự lưu.

Công binh Việt Nam gia cố cầu, tường, bao cát và công sự nguyên vẹn thêm 2 độ bền một lần. Dân quân Nhật Bản có thể đổ bộ chéo. AI kiểm tra bãi xuống quân trước khi ghép và di chuyển phương tiện. Đức giữ nguyên thông số. Học thuyết chưa bật cho phòng IP.

### Camera và đồ họa

Khi phóng to, kéo hai ngón để dịch bàn hoặc chụm và tách hai ngón để đổi độ phóng. Trên máy tính, dùng **WASD**, **phím mũi tên** hoặc kéo chuột phải để đi tới góc bàn. Chọn **Toàn cảnh** để trở về vị trí ban đầu. Mức Cao yêu cầu MSAA 4×, bổ sung bóng mềm khi bật Bóng đổ và phản sáng trên nước, địa hình và quân.



## VN-14 · Học viện thực địa và hiệu ứng chiến trường

[Xem video VN-14](QA/VN14/preview.mp4) · [Ảnh và kết quả kiểm thử](QA/VN14/) · [Kế hoạch chiến thuật](TACTICS-ROADMAP.md)

[Tải APK và Windows ZIP](#phiên-bản-và-tải-bản-chơi-thử) · Video có chớp sáng. Hai gói chơi thử chạy ngoại tuyến.

- Mở **Luật và video → Sổ tay nâng cao**. Mười chương có sơ đồ và nút mở bài thực hành. Đổi ngôn ngữ trong Cài đặt để đọc bằng tiếng Anh.
- **Huấn luyện** có 8 bài cơ bản và 8 bài thực địa. **Giải thế cờ** có 12 thế một nước và 16 thế phối hợp trong một lượt. Chọn **Đến phần nâng cao** để đi thẳng tới nội dung mới. Gợi ý thay đổi sau mỗi lệnh. Hoàn thành theo cách khác vẫn được ghi nhận nếu hạ được Tư lệnh trong lượt.
- Bật hiệu ứng ở mức **Vừa** hoặc **Cao** để xem ánh lửa phản chiếu trên mặt nước và kim loại, khói cuộn, mưa tạt, chớp và sương tầng thấp. Thử **Phòng trưng bày → Xe tăng → Xem hoạt cảnh**, hoặc mở các thế **Trinh sát đêm** và **Ba mũi trong bão**.
- [Kế hoạch năng lực cho 11 quốc gia](TACTICS-ROADMAP.md) đang chờ duyệt. VN-14 giữ cân bằng hiện tại.

## VN-13-1 · Hai đội hình đối mặt

[Tải APK và Windows ZIP](#phiên-bản-và-tải-bản-chơi-thử) · [Xem chuyển động](QA/VN13-1/motion.mp4) · [So sánh 10 quốc gia](QA/VN13-1/)

Đỏ nhìn về hàng 12, Xanh nhìn về hàng 1. Xoay camera để quan sát từ bên sườn, hai đội vẫn nhìn về phía đối phương. Khi hành động, quân xoay theo hướng di chuyển hoặc mục tiêu rồi quay lại hướng của phe mình. Quân ngồi trên phương tiện nhìn cùng hướng với quân chở.

Chọn **Cài đặt → Đồ họa → Vừa hoặc Cao** để xem 110 mẫu mới của 10 quốc gia bên cạnh 11 mẫu Việt Nam. Mức **Thấp** giữ bộ cũ. Trên điện thoại, nếu game mở ở mức Thấp, hãy chuyển sang Vừa để xem bộ mới. Tạo hình thay đổi theo quốc gia, chỉ số và luật chơi giữ nguyên.

![Hai phe trong trận đấu trên Unity WebGL](QA/VN13-1/opponents.jpg)

## VN-13 · Không kích và hiệu ứng chiến đấu

Chọn **Không quân → ô có quân địch → Bắn tại chỗ** khi có nhiều cách tấn công. Máy bay bay tới thả bom, nghiêng cánh rồi quay về ô xuất phát. Nếu gặp vùng cấm của Phòng không hoặc Tên lửa, máy bay rơi trước khi thả bom. Dấu **×** báo trước mất quân đã biết. Dấu **?** cảnh báo đường bay đi vào vùng chưa quan sát.

- **Xem thử** trong Phòng trưng bày bằng cách chọn Việt Nam, Không quân và hoạt cảnh **Bắn tại chỗ · Thả bom**. Xe tăng bắn thẳng, Pháo binh bắn theo đường cong, Tên lửa có vệt phụt và Phòng không phát sóng xanh. Nhân vật bắn từng loạt khi giao tranh với quân người.
- **Đồ họa Vừa và Cao** dùng 11 mẫu Việt Nam mới với chuyển động và vật liệu chi tiết hơn. Mức Thấp giữ mẫu cũ. [Video chiến đấu](QA/VN13/sortie.mp4) · [Bảng 11 mẫu](QA/VN13/lineup.png) · [So sánh hình ảnh và hiệu năng](QA/VN13/README.md)
- **[Tải bản chơi thử Android và Windows x64](#phiên-bản-và-tải-bản-chơi-thử)** để chơi ngoại tuyến. Với WebGL, [dựng từ mã nguồn](#phát-triển-từ-mã-nguồn) rồi chạy `StartGame.bat`.

[![Không quân thả bom trong Unity WebGL](QA/VN13/sortie.jpg)](QA/VN13/sortie.mp4)

## Có gì mới trong VN-12

Chọn **Chơi mới → Chiến thuật nâng cao** để bắt đầu ván VN-12 với AI hoặc hai người cùng máy. Trên web, bạn có thể tạo phòng riêng qua IP. Các bản lưu từ VN-11 trở về trước tiếp tục dùng luật gốc.

- **Cảnh giới** tiêu tốn một trong ba lệnh. Chọn quân chiến đấu mặt đất, chạm **Cảnh giới** để xem vùng vàng rồi nhấn **Cảnh giới · 1 lệnh**. Quân có thể phản ứng một lần trước lượt kế tiếp của mình.
- **Đồi và hào** tăng một ô tầm đánh của quân chiến đấu mặt đất. Đồi còn tăng một ô tầm nhìn. Đi qua đồi hoặc hào và rời hào tốn thêm một ô di chuyển. Bảng quân cho biết tầm đi, đánh, nhìn. Điểm sáng trên bản đồ tính cả chi phí dọc đường.
- **Không quân** bay qua quân khác và tán cây. Núi chắn đường bay. Quân trong rừng được che khỏi máy bay ngay cả khi đồng đội thấy họ. Tên lửa có thể phá một ô rừng trống hoặc có quân mà không trừ HP của quân.
- **Dự báo** liệt kê ô bùn, ngập nông của vòng hiện tại và vòng kế. Mưa, bão, sương, mây và nắng thay đổi ánh sáng, âm thanh hoặc hiệu ứng trên bản đồ. Bùn và ngập nông làm chậm quân trên bộ.

[Xem hướng dẫn, ảnh và báo cáo kiểm thử VN-12](QA/VN12.md)

![Vùng cảnh giới trong Chiến thuật nâng cao](QA/vn12-watch.jpg)

## Điểm nổi bật của VN-11

Chọn **Chơi mới → Chiến thuật nâng cao** để thử với máy hoặc hai người cùng thiết bị. Bản web còn hỗ trợ phòng riêng qua IP. Ván đang chơi từ VN-10 giữ luật cũ.

- Mở bảng dự báo để theo dõi chu kỳ **hai vòng ngày, hai vòng đêm**. Ban đêm tầm nhìn giảm một ô. Bạn vẫn nhìn thấy các ô kề, kể cả đường chéo.
- Sương mù giữ địa hình đã biết và ẩn thay đổi của đối thủ. Dấu **?** ghi vị trí cuối trong một vòng. Khi bay vào vùng chưa quan sát, bạn chỉ nhận cảnh báo chung.
- Chọn **Công binh → Công trình → ô đất trống liền kề** để đặt bao cát hoặc dựng công sự hai bước. Mỗi phe có thể giữ bốn công trình. Cầu bị phá có thể xây lại.
- Chọn **Công trình → Phá địa hình** trên ô kề có độ bền để mở đường. Lệnh này chỉ tác động lên địa hình. Mục tiêu chính vẫn là hạ Tư lệnh.
- AI dùng thông tin theo phe và hạn chế đi lặp. Mở **Xem lại** để chuyển giữa Toàn bàn, Đỏ và Xanh.

[Xem cách thử và kết quả tự đấu](QA/VN11.md)

![Bước sang vòng đêm trong Chiến thuật nâng cao](QA/vn11-night.jpg)

## Điểm nổi bật của VN-10

- Chọn **Chơi mới → Chiến thuật nâng cao** để đấu máy hoặc chơi hai người. Trên trình duyệt, **Chơi qua IP** cũng có lựa chọn này. Cả hai chế độ Chiến thuật đều thắng khi hạ Tư lệnh. Hai Sở chỉ huy mỗi phe vẫn ở vị trí cũ.
- Bản đồ bất đối xứng thay đổi mỗi trận. Chạm **dự báo** để xem địa hình và các ô đặc biệt. Đồi dừng bước, núi chặn đường bộ, đá ngầm chặn tàu. Tầm bay giảm từ 4 xuống 3 khi mưa và 2 khi bão. Hai phe cùng chịu thời tiết trong một vòng.
- Biểu tượng ♣ đánh dấu quân mình đang ẩn trong rừng. Bộ binh, Dân quân và Công binh đi riêng có thể ẩn. Quân đứng kề, kể cả đường chéo, phát hiện nhau. Tấn công sẽ làm lộ vị trí. Hai người cùng máy có màn hình chuyển lượt.
- Trong cả hai chế độ Chiến thuật, Sở chỉ huy có 12 HP. Khi đồn bị phá, Tư lệnh ở lại ô đó với HP hiện tại. Bộ binh có thể lặn xuống biển và đi thêm một ô khi bơi. Tầm bắt vẫn là một ô.
- Ván mới có vòng cấm bay của Phòng không bán kính 1 ô và Tên lửa 2 ô. Ván đã lưu dùng luật theo phiên bản cũ.
- Nghe thử 363 câu thoại tổng hợp trong **Phòng trưng bày**. Nhạc nền tự hạ khi quân lên tiếng. [Xem kết quả kiểm thử VN-10](QA/VN10.md).

## Điểm nổi bật của VN-08

- Mở **Luật và video** để xem 15 đoạn ghi trực tiếp từ WebGL, kèm chú thích tiếng Việt, bảng thông số và ảnh của 11 loại quân.
- Chọn **Tối giản** trong Chơi mới hoặc Chơi qua IP. Mỗi bên có 13 quân, đủ 11 loại. Vẫn áp dụng luật chiếu của Cổ điển.
- Không quân đi tối đa 4 ô kể cả bên kia sông. Khi chọn máy bay, dấu × báo trước mất quân. Vùng tròn của Tên lửa đối phương có bán kính 2 ô. Vào hoặc đi xuyên vùng sẽ rơi ở ô bị phủ đầu tiên, kể cả khi ô đích nằm ngoài vòng.
- Huy hiệu Anh hùng được giữ đến hết ván. Mở **Phòng trưng bày → ★ Anh hùng** để xem từng mẫu và nút **Thoại** để nghe giọng quốc gia. Tùy chọn đồ họa và âm lượng được lưu trên thiết bị.
- Bản lưu VN-07 dùng luật bay cũ. Giữ [bản VN-07](https://github.com/TrungTHTR/lac-hong-tactics/releases/tag/vn07-preview-1) để so sánh. Xem [ghi chú và cách tái tạo VN-08](QA/VN08.md).

## Phiên bản và tải bản chơi thử

<!-- previews:start -->

| Phiên bản | Android | Windows x64 |
|---|---|---|
| [VN-15-4](Releases/VN-15-4/) · Mới nhất | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-4-preview-1/LacHong-Android-Preview.apk) · 483 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-4-preview-1/LacHong-Windows-x64-Preview.zip) · 462 MiB |
| [VN-15-3](Releases/VN-15-3/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-3-preview-1/LacHong-Android-Preview.apk) · 483 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-3-preview-1/LacHong-Windows-x64-Preview.zip) · 462 MiB |
| [VN-15B](Releases/VN-15B/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15b-preview-1/LacHong-Android-Preview.apk) · 483 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15b-preview-1/LacHong-Windows-x64-Preview.zip) · 462 MiB |
| [VN-15-1](Releases/VN-15-1/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-1-preview-2/LacHong-Android-Preview.apk) · 483 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn15-1-preview-2/LacHong-Windows-x64-Preview.zip) · 462 MiB |
| [VN-14](Releases/VN-14/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn14-preview-1/LacHong-Android-Preview.apk) · 464 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn14-preview-1/LacHong-Windows-x64-Preview.zip) · 443 MiB |
| [VN-13-1](Releases/VN-13-1/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn13-1-preview-1/LacHong-Android-Preview.apk) · 464 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn13-1-preview-1/LacHong-Windows-x64-Preview.zip) · 443 MiB |
| [VN-13](Releases/VN-13/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn13-preview-1/LacHong-Android-Preview.apk) · 266 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn13-preview-1/LacHong-Windows-x64-Preview.zip) · 279 MiB |
| [VN-12](Releases/VN-12/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn12-preview-1/LacHong-Android-Preview.apk) · 246 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn12-preview-1/LacHong-Windows-x64-Preview.zip) · 262 MiB |
| [VN-11](Releases/VN-11/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn11-preview-1/LacHong-Android-Preview.apk) · 246 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn11-preview-1/LacHong-Windows-x64-Preview.zip) · 261 MiB |
| [VN-10](Releases/VN-10/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn10-preview-1/LacHong-Android-Preview.apk) · 246 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn10-preview-1/LacHong-Windows-x64-Preview.zip) · 261 MiB |
| [VN-08](Releases/VN-08/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn08-preview-1/LacHong-Android-Preview.apk) · 244 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn08-preview-1/LacHong-Windows-x64-Preview.zip) · 259 MiB |
| [VN-07](Releases/VN-07/) | [Tải APK](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn07-preview-1/LacHong-Android-Preview.apk) · 222 MiB | [Tải ZIP](https://github.com/TrungTHTR/lac-hong-tactics/releases/download/vn07-preview-1/LacHong-Windows-x64-Preview.zip) · 237 MiB |

<!-- previews:end -->

Thư mục [Releases](Releases/) lưu từng phiên bản bằng Git LFS.

[Hướng dẫn build và kiểm thử](Players/README.md)

- **Android** · Cài `LacHong-Android-Preview.apk` trên Android 10 trở lên. Xoay ngang màn hình, chạm quân rồi chạm điểm đến để đi ngay. Kéo một ngón để xoay, dùng hai ngón để dịch và thu phóng.
- **Windows x64** · Giải nén toàn bộ `LacHong-Windows-x64-Preview.zip`, giữ thư mục Game bên cạnh LacHong.exe rồi mở game. Cần Edge WebView2 Runtime.

Hai bản thử chạy WebGL ngoại tuyến, hỗ trợ AI và hai người cùng máy. Đã thử [cập nhật từ VN-13 trên Android 15 giả lập](QA/VN13-1/android.png) và chạy bản giải nén trên Windows x64. Chưa kiểm tra trên điện thoại thật. Hướng dẫn máy chủ bên dưới dành cho bản trình duyệt.

## Bắt đầu nhanh

Dùng Chrome hoặc Edge trên máy tính. Nếu nhận bản ZIP Windows x64, giải nén toàn bộ rồi chọn một cách chạy bên dưới. Nếu vừa clone repo, hãy [build WebGL từ mã nguồn](#phát-triển-từ-mã-nguồn) trước. Kho mã nguồn công khai trên GitHub. Với bản chạy tại máy, giữ máy chủ hoạt động trong suốt trận. Để phục vụ game từ VPS, xem [triển khai Oracle Singapore](#máy-chủ-oracle-singapore).

| Muốn chơi | Chạy trên máy chủ | Mở trên máy chủ |
|---|---|---|
| Đấu AI, hai người cùng máy, huấn luyện hoặc xem lại | `StartGame.bat` với Python 3.10+ | [Game tại máy](http://127.0.0.1:8765/) |
| Hai người trong LAN tin cậy | `StartLAN.bat` | [Tạo phòng LAN](http://127.0.0.1:8766/) |
| Hai người ở khác mạng qua VPN riêng | `StartVPN.bat` | [Đăng nhập Tailscale](http://127.0.0.1:8766/vpn) rồi [tạo phòng](http://127.0.0.1:8766/) |

**Chơi cùng bạn bè** · Chọn **Chơi qua IP → Tạo phòng** rồi gửi link mời. Chủ phòng cầm Đỏ, khách cầm Xanh. Hai chế độ máy chủ phòng dùng chung cổng 8766, chỉ chạy một chế độ tại một thời điểm. [Xem hướng dẫn kết nối](#chơi-qua-ip).

## Điều khiển và lưu ván

- Bấm vào quân để hiện tên đầy đủ. Nếu quân đang chở khách, chọn thành viên trong bảng thông tin để xem lệnh tách. Xem trước sát thương trên mục tiêu. Chạm điểm sáng để đi ngay. Hộp thoại dành cho việc ghép hoặc chọn thành viên. Khi có hai cách bắt, chọn trên thanh hành động.
- Kéo chuột để xoay, kéo chuột phải để dịch chuyển và cuộn để thu phóng. **Space** bỏ qua hoạt cảnh. **Esc** mở hoặc đóng menu.
- Khi chơi tại máy, dùng **Menu → Lưu ván** hoặc **Lịch sử và xem lại** để xuất nhập bản ghi JSON. Dữ liệu trình duyệt tách riêng theo địa chỉ và cổng.
- Trong phòng mạng, mở menu không dừng ván. Sau khi tải lại, chọn **Chơi qua IP → Trở lại phòng** trong cùng tab. Ván đã kết thúc được lưu vào lịch sử của mỗi bên.

## Chơi qua IP

### Qua Internet bằng VPN riêng

1. Giải nén ZIP trên Windows x64. Chạy **StartVPN.bat** rồi mở [đăng nhập trên máy chủ](http://127.0.0.1:8766/vpn). Xác nhận thiết bị **lac-hong** trong mạng Tailscale của bạn. Không gửi đường dẫn đăng nhập cho người khác.
2. Mở [game trên máy chủ](http://127.0.0.1:8766/). Chọn **Chơi qua IP → Tạo phòng**. Gửi link IP VPN kèm mã phòng cho người chơi Xanh.
3. Người chơi Xanh dùng [Tailscale](https://tailscale.com/download/windows) và kết nối vào mạng riêng có quyền truy cập thiết bị lac-hong. Có thể dùng [chia sẻ một thiết bị](https://tailscale.com/docs/features/sharing) nếu người chơi ở mạng Tailscale khác. Mở link mời và bấm **Vào phòng**.
4. Giữ máy chủ hoạt động. Ctrl+C kết thúc phiên. Chế độ này chỉ phục vụ trên máy chủ và VPN. Không cần mở cổng router hoặc chạy StartLAN.bat cùng lúc.

Máy chủ dùng [tsnet](https://tailscale.com/docs/features/tsnet). Thông tin đăng nhập thiết bị nằm ngoài repo tại `%APPDATA%/LacHong/PrivateVPN`. Không chia sẻ thư mục này. Mã phòng dùng để nhận ghế Xanh. Những thiết bị có quyền truy cập máy chủ VPN có thể tải game.

### Chỉ dùng trong LAN tin cậy

1. Máy chủ chạy **StartLAN.bat** rồi mở [Lạc Hồng trên máy chủ](http://127.0.0.1:8766/). Giữ cửa sổ máy chủ trong suốt trận. Nếu dùng mã nguồn, hãy build WebGL trước khi chạy.
2. Chọn **Chơi qua IP**, chọn luật và quốc gia rồi bấm **Tạo phòng**. Chủ phòng chơi Đỏ, đi trước.
3. Bấm **Sao chép** cạnh IP mạng chung và gửi link cho người chơi Xanh. Khách mở link rồi bấm **Vào phòng**. Nếu mở trang chủ ở cùng IP và cổng 8766, khách có thể nhập mã 8 ký tự. Máy khách chỉ cần trình duyệt.
4. Nếu tải lại trang, chọn **Chơi qua IP → Trở lại phòng** trong cùng tab, cùng địa chỉ. Khi hết trận, mỗi người có thể xem lại từ lịch sử của mình. Ctrl+C dừng máy chủ. Khi khởi động lại cùng thư mục dữ liệu, các phòng còn hạn sẽ được phục hồi từ SQLite.

StartLAN phục vụ game qua HTTP trên các địa chỉ IPv4 riêng mà máy chủ nhận diện. Các máy có thể truy cập cổng này cũng có thể tải bản WebGL. Chỉ dùng trên mạng tin cậy và không chuyển tiếp cổng 8766 ra Internet.

### Khi gặp sự cố

| Hiện tượng | Cách xử lý |
|---|---|
| Bấm Chơi qua IP nhưng chỉ thấy hướng dẫn | Trang đang dùng cổng 8765. Chạy một máy chủ phòng rồi mở cổng 8766. |
| VPN đang chờ đăng nhập | Trên máy chủ, mở [trang xác thực](http://127.0.0.1:8766/vpn). Sau khi có IP VPN, quay lại game và chọn **Thử lại**. |
| Khách không mở được game | Kiểm tra máy chủ còn chạy và link dùng IP chung. Địa chỉ 127.0.0.1 chỉ dùng trên chính máy chủ. Với VPN, kiểm tra quyền vào thiết bị lac-hong. Với LAN, kiểm tra kết nối TCP 8766 trong mạng riêng. |
| Phòng đầy sau khi tải lại trang | Dùng **Trở lại phòng** trong tab và địa chỉ cũ. Mã phòng không thay thế khóa ghế. |
| Mất kết nối | Giữ tab mở để game thử lại. Phòng hết hạn sau 30 phút cả hai bên không liên lạc với máy chủ. Thời gian máy chủ ngừng chạy vẫn tính vào hạn này. |

## Máy chủ Oracle Singapore

Bản Linux ARM64 chạy Docker trên VPS, dùng Tailscale Serve để cung cấp HTTPS qua tên MagicDNS. Trình duyệt đã kết nối mạng riêng mở địa chỉ HTTPS của máy chủ rồi chọn **Chơi qua IP**. Link mời dùng chính tên miền đó. Không cần chạy StartVPN.bat trên máy người chơi.

- [Hướng dẫn triển khai, cấu hình GitHub, kiểm tra và phục hồi](https://github.com/TrungTHTR/lac-hong-tactics/blob/codex/unity-tactical-game/Deploy/README.md)
- [GitHub Actions · Oracle ARM64](https://github.com/TrungTHTR/lac-hong-tactics/actions/workflows/oci-arm64.yml) kiểm thử Docker trước khi triển khai. Mặc định chỉ kiểm thử.
- SQLite lưu phòng trong volume `lac-hong-rooms` trên VPS hoặc `RoomsData/rooms.sqlite3` cạnh thư mục Build khi chạy trực tiếp. Giữ dữ liệu này riêng tư. Các máy chủ khác nhau có kho phòng độc lập.

## Luật và mặc định

- Luật cộng đồng tham khảo từ [bài cơ bản](https://www.cotulenh.vn/kien-thuc/luat-choi-co-tu-lenh) và [hướng dẫn](https://www.cotulenh.vn/guide). Danh hiệu Anh hùng chỉ thay đổi tạo hình. Chưa tính điểm chiếm Sở chỉ huy.
- Cổ điển dùng một lệnh mỗi lượt. Bắt Tư lệnh hoặc chiếu hết để thắng. Khi có nhiều cách bắt, chọn tiến vào hoặc đứng tại chỗ. Chọn nhóm quân, sau đó chọn quân thành viên để tách. Tư lệnh trong nhóm được che mặt.
- Chiến thuật dùng tối đa ba lệnh cho ba quân, có thể kết thúc sau lệnh đầu. Quân chở và thành viên liên quan không thể lặp hành động trong lượt. Không áp dụng chiếu. Mất Tư lệnh là thua.
- Che chắn giảm 1 hoặc 2 máu sát thương, tối thiểu còn 1. Nếu quân đích sống sót, quân đánh giữ nguyên vị trí. Ván hòa nếu cùng trạng thái xuất hiện ba lần hoặc hết nước hợp lệ ngoài thế chiếu. Hai bên dùng cùng chỉ số.
- Một số tình huống không có mô tả chi tiết trong bài cơ bản được quy định trong mã trò chơi, gồm tương tác địa hình hỗn hợp, nhóm quân, vùng cấm, cách tính lặp thế và hòa. Đây là biến thể thử nghiệm độc lập.

## Xem thử hiệu ứng

Chọn **Phòng trưng bày**, chọn quốc gia và quân, rồi bấm **Xem hoạt cảnh**. Với nhân vật và phương tiện của cả 11 quốc gia, chọn **Đánh quân người**, **Đánh phương tiện**, **Đánh máy bay** hoặc **Khi bị hạ**. Đây là các cảnh diễn thử, có thể xem cả những cặp quân mà luật không cho phép gặp nhau trong trận. Sở chỉ huy giữ cảnh mặc định. Mỗi lần xem dùng hai mẫu riêng và không ghi vào ván đang lưu. Nhấn Space để bỏ qua. Cài đặt rung màn hình và âm lượng có hiệu lực trong phần xem thử.

Trong trận, sát thương chưa đủ để loại quân chỉ làm quân rung nhẹ. Khi bị loại, bốn loại quân người chuyển sang hoạt cảnh ngã. Các mẫu còn lại có chớp sáng, khói và mảnh lửa. Tắt lưới và dùng con lăn để nhìn sát mặt nước, bờ đá và tre ven bàn.

Hai bản ghi mẫu nằm trong thư mục samples của ZIP, hoặc QA/samples trong mã nguồn. Mở **Lịch sử và xem lại → Nhập ván đã lưu**, chọn classic.json hoặc tactical.json, sau đó nhấn **Xem lại** ở màn hình kết quả.

## Duyệt mỹ thuật VN-07

Mở [QA/World.html](QA/World.html) trên máy để đối chiếu VN-07 với VN-06 hoặc so sánh hai quốc gia, xem 44 chân dung, 121 ảnh toàn mẫu, bảng lưới và [phim WebGL](QA/world/film.webm). Sau khi chạy **StartGame.bat**, nút **Mở trong game** đưa bạn đến đúng mẫu và tình huống đã chọn. Ví dụ [Bộ binh Hoa Kỳ](http://127.0.0.1:8765/?review=world&nation=1&kind=2) và [Hải quân Trung Quốc](http://127.0.0.1:8765/?review=world&nation=6&kind=10&scene=wingtank).

![Mười một chân dung Bộ binh trong Unity WebGL](QA/world/portraits.jpg)

[Xe tăng](QA/world/fleet-5.jpg) · [Không quân](QA/world/fleet-9.jpg) · [Hải quân](QA/world/fleet-10.jpg)

## Tư liệu Việt Nam ở VN-06

![Tư lệnh, Bộ binh, Dân quân và Công binh trong sáu tư thế](QA/poses.png)

[Video cõng quân](QA/transport.webm) · [14 cảnh ăn quân có âm thanh](QA/actions.webm) · [So sánh hai phiên bản tại máy](QA/Review.html) · [Video chuyển động](QA/motion.webm) · [Ảnh từ WebGL](QA/vn) · [Video phương tiện](QA/fleet.webm) · [Video hoạt cảnh](QA/review.webm) · [Mẫu toàn bàn](QA/vietnam-2.png)

Mở **QA/Review.html** sau khi giải nén để xem ảnh cũ và mới, bốn góc nhân vật, sáu phương tiện, năm video và bảng mẫu. Trong **Phòng trưng bày → Việt Nam**, chọn **Chân dung** để thấy chớp mắt và chuyển hướng nhìn. **Bàn tay** theo cổ tay để xem độ cong của ngón và nếp ở tay áo. **Nhận lệnh** phát cử chỉ giơ tay và gật đầu trong phòng trưng bày. **Biểu cảm** đưa máy quay đến gần khuôn mặt trong lúc thực hiện cử chỉ. **Đi bộ** đưa camera về toàn thân. **Đứng nghỉ** cho xem nhịp thở và chuyển trọng tâm. Kéo chuột để xoay, cuộn để thu phóng và dùng **Cận cảnh** để xem trang phục hoặc bề mặt xe. Khi máy chủ đã chạy, có thể [mở thẳng Bộ binh](http://127.0.0.1:8765/?review=vn&kind=2) hoặc [xem Xe tăng](http://127.0.0.1:8765/?review=vn&kind=5).

VN-06 điều chỉnh dáng cầm hai tay, độ trễ giữa hông và vai, chuyển động khi đổi tư thế và nhịp camera lúc ăn quân. Mở Bộ binh [gặp quân người](http://127.0.0.1:8765/?review=vn&kind=2&scene=person) hoặc [gặp phương tiện](http://127.0.0.1:8765/?review=vn&kind=2&scene=vehicle) rồi bấm **Xem hoạt cảnh**. Chọn **Việt Nam → Không quân → Bay một vòng** để xem máy bay nghiêng cánh và trở về điểm đầu. Các phương tiện còn lại tự chạy hoạt cảnh ngay cả khi chọn **Cận cảnh**.

Khi Unity đang build vào thư mục Build, chờ lệnh hoàn tất trước khi mở hoặc tải lại trang. Unity có thể ghi tệp dữ liệu sớm hơn mã WebAssembly. Tệp từ hai bản khác nhau có thể làm trình duyệt dừng ở màn hình tải.

## Duyệt vận chuyển

Sau khi bật máy chủ, chọn một đường dẫn và bấm **Xem hoạt cảnh**. Xoay bằng cách kéo chuột sau khi quân đã lên đủ. Trong danh sách **Hoạt cảnh** có cả phương án chở lẻ.

| Mẫu Việt Nam | Tình huống |
|---|---|
| Xe tăng | [Bộ binh leo lên ghế bên xe](http://127.0.0.1:8765/?review=vn&kind=5&scene=troop) |
| Máy bay | [Chở xe tăng và Bộ binh](http://127.0.0.1:8765/?review=vn&kind=9&scene=lift) |
| Hải quân | [Chở máy bay và xe tăng](http://127.0.0.1:8765/?review=vn&kind=10&scene=wingtank) · [Chở máy bay và Bộ binh](http://127.0.0.1:8765/?review=vn&kind=10&scene=wingtroop) |

Trong trận có thể thử nhanh bằng **Huấn luyện** bài 6 và 7. Cõng và tách giữ góc toàn bàn. Khi tua replay, mô hình được dựng theo trạng thái sau nước đã chọn.

## Phát triển từ mã nguồn

Để đóng gói VPN, cài thêm Go 1.27.4 trở lên. Dùng Unity Editor 6000.3.30f1 cùng Web Build Support, URP 17.3, Blender 5.3, .NET SDK 11 và Python 3.12. Repository đã kèm FBX và âm thanh. Không cần chạy lại bước tạo tài nguyên khi chỉ đổi gameplay.

```powershell
dotnet run --project Checks -c Release
./Tools/build.ps1
python Tools/serve.py
```

Khi chỉ thay đổi FBX, dùng `./Tools/packs.ps1` để cập nhật 11 gói mô hình. Chạy `python Tools/audit.py` để kiểm tra danh mục và `node Tools/verify-content.cjs` để kiểm thử 50 bài và mở lần lượt 121 mẫu bằng trình duyệt.

### Kiểm tra và đóng gói

| Mục tiêu | Lệnh từ thư mục gốc |
|---|---|
| Biên dịch máy chủ dùng chung luật Unity | `dotnet build Rooms -c Release` |
| Kiểm tra lớp kết nối VPN | `go -C PrivateVPN test .` |
| Kiểm tra hai bên trên Chrome và Edge khi StartLAN đang chạy | `node Tools/rooms.cjs` |
| Kiểm tra chặn tạo phòng khi StartVPN đang chờ đăng nhập lần đầu | `node Tools/check-vpn.cjs` |
| Tạo thư mục BuildLocal và BuildLocal.zip cho Windows x64 | `./Tools/package.ps1` |

Các bài kiểm tra trình duyệt cần Playwright. Dừng máy chủ trước khi đóng gói để tránh khóa các tệp thực thi. Trong cửa sổ khác, cài Playwright bằng `npm install --no-save playwright`, sau đó chạy `node Tools/smoke.cjs chrome` và `node Tools/smoke.cjs msedge` trên máy đã cài hai trình duyệt. Dùng `node Tools/motion-vn.cjs` để chụp và quay bốn nhân vật. Chạy lại với `node Tools/motion-vn.cjs --film-only` để ghi video riêng, tránh khựng hình khi chụp ảnh. Thêm `--fleet` để ghi riêng phương tiện. Cờ `--stills-only` chỉ chụp ảnh. Dùng `node Tools/review-vn.cjs` để chụp 11 mẫu ở hai góc từ phòng trưng bày và `node Tools/review.cjs` để quay video WebM từ canvas, kiểm tra sự kiện và chụp các cảnh tiêu biểu vào QA. Giao diện HTML nằm trong Web. Scene Delta chạy logic C# và render 3D. Cần build Web để dùng đầy đủ giao diện. Không mở trực tiếp index.html qua file://.
