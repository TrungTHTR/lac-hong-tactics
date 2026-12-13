# Lạc Hồng · VN-06 · Kiểm thử nội bộ ngày 13/12/2026

## VN-06 mở rộng · 10 quốc gia

- Mở [trang đối chiếu](World.html) để xem 110 ảnh mẫu và 40 chân dung Unity. Chọn **Cả 10 bộ** để xem theo loại quân. Mỗi quốc gia có hai bảng Blender cho LOD0 và LOD2, thêm một bảng góc nhìn Bộ binh và một phương tiện đại diện. Ảnh lưới nằm ở cột cuối. [Phim WebGL](world/film.webm) ghi mười phân đoạn. Các [mốc](world/film.json) tính theo mili giây.
- [Báo cáo LOD0](world/summary.json) ghi nhận 110 mẫu qua kiểm tra lưới ở tư thế nghỉ. Giới hạn kiểm tra nêu ở phần bộ gốc. UV chồng để chia sẻ vật liệu, đa giác nhiều cạnh, mặt khuất, chi tiết nằm bên trong và chênh cao gốc vẫn được công cụ cảnh báo. Không suy rộng kết quả này cho mọi tư thế hoặc cấp LOD.
- [Nhập ngược FBX](reimport.json) kiểm tra 121 mẫu, mỗi mẫu 3 LOD và 2 lớp UV. Đối chiếu số khung và biên độ lớn nhất của ma trận xương tại 3 thời điểm với VN-06. [Unity](world/unity.csv) ghi tên clip, điểm phát hiệu ứng và số thành phần dựng hình. Mười báo cáo *-acting.json kiểm tra 17 kênh riêng trong 97 khung nhận lệnh trên 40 nhân vật. Mười báo cáo *-fleet.json kiểm tra chu kỳ 145 khung trên 60 phương tiện, điểm hiệu ứng và liên kết xương cả 3 LOD.
- [Vận chuyển](world/transport-board.json) dùng 6 trận với 5 cặp quốc gia, kiểm tra leo xe, rời xe, lên máy bay và hai cấu hình đầy tải của tàu. Sau khi tải lại trang và tua replay, vị trí hành khách khớp với vị trí phương tiện. [Kiểm thử giao diện](interaction.json) đã mở 121 mẫu và thử phát rồi bỏ qua 121 hoạt cảnh, không ghi nhận lỗi.
- [Chrome](world/chrome.json) và [Edge](world/msedge.json) qua thử nghiệm AI Trung Quốc và Ấn Độ, tải lại ván, replay và chiến thuật Nhật Bản và Hoa Kỳ. Lấy mẫu khi toàn bàn đứng yên sau lượt máy ở 1920 × 1080 trên GTX 1060. Unity báo lần lượt 97,4 và 95,8 FPS tại thời điểm lấy số liệu. Nhịp requestAnimationFrame trình duyệt khác tốc độ dựng hình Unity. Chưa đo độ ổn định dài hạn hoặc trong mọi cảnh. Dung lượng từng gói ngoài Việt Nam là 17,87–18,28 MB, tải theo quốc gia được chọn.

## Tư liệu bộ gốc Việt Nam

- [Bảng mẫu cận](vietnam-0.png) và [mẫu toàn bàn](vietnam-2.png) dựng từ Blender. [Ảnh WebGL](vn) và [báo cáo](vn/report.json) chụp qua đường dẫn review, chọn lần lượt 11 mẫu, đổi góc, kiểm tra không ghi ván trong phòng trưng bày và đếm 38 quân khi bắt đầu trận.
- Cả 11 lưới LOD0 Việt Nam ở tư thế nghỉ qua kiểm tra game của blender-asset-qa. Không còn lỗi mặt trùng nhấp nháy hoặc chi tiết rời do công cụ phát hiện. Các cảnh báo còn lại được lưu trong [vietnam-models.json](vietnam-models.json). LOD0 có 4.740–29.744 tam giác, LOD2 có 252–2.900 tam giác. Một số mẫu đơn giản thấp hơn dự kiến 15.000 tam giác cận cảnh. Giữ chúng để duyệt hình trước khi thêm chi tiết.
- Gói Việt Nam 14.997.042 byte, lõi WebGL và giao diện 16.423.698 byte theo [content.json](content.json). Gói quốc gia không bao gồm atlas DongSon và mặt nạ Weathering nằm trong Resources của Unity.
- [So sánh tại máy](Review.html) đối chiếu bốn nhân vật với VN-05 ở góc bàn tay, cận cảnh, đi bộ và nhận lệnh. Sáu phương tiện có ảnh chi tiết hai phiên bản và ảnh hành động. Ảnh chụp theo thời gian thực nên có thể chênh vài khung hình.
- [14 hoạt cảnh](actions.webm) có âm thanh. [Biên bản](actions.json) ghi thời điểm bắt đầu mỗi cảnh theo mili giây, quân tham gia và hai tín hiệu âm thanh hành động, bị loại. Bốn cặp cảnh nhân vật và sáu cảnh phương tiện đều được quay trong phòng trưng bày. Chạy lại bằng `node Tools/motion-vn.cjs --action --stills-only` rồi `node Tools/motion-vn.cjs --action --film-only` khi máy chủ đang mở. Chụp ảnh riêng giúp tránh khựng lúc trình duyệt lấy ảnh từ GPU.
- [Bộ ảnh leo và ngồi](climb.png) dùng lưới đã biến dạng trong Blender. Mỗi hàng là một nhân vật. Bảng này dùng để kiểm tra chân, hông và tay. Hình trên phương tiện ở trang đối chiếu được chụp từ Unity. Chuyển động ngồi cũng được tạo cho Công binh để kiểm tra bộ khung chung, luật cõng hiện tại chỉ cho phép ba quân người còn lại lên các phương tiện này.
- [Bản quay vận chuyển](transport.webm) gồm bốn tình huống. [Danh sách mốc](transport.json) tính bằng mili giây. Chạy `node Tools/motion-vn.cjs --cargo --film-only` để thu video có tiếng. Chạy `node Tools/motion-vn.cjs --cargo --all --stills-only` để chụp hai ảnh cho từng tình huống trong chín lựa chọn. [Kiểm tra trên bàn](transport-board.json) dùng `node Tools/transport.cjs` trên hồ sơ trình duyệt mới, kiểm tra hành khách, vị trí, nhãn, lưu tự động, tải lại và tua theo nước đi. Sáu ván thử đều hoàn tất. Hai ván cuối ghép hai đội hình đầy tải trên tàu cho cả hai phe. Xem [xe tăng chở Dân quân](vn/board-tank-near.jpg), [máy bay chở hai quân](vn/board-air-near.jpg), [tàu chở máy bay và xe tăng](vn/board-deck-near.jpg), [tàu chở máy bay và Bộ binh](vn/board-airwing-near.jpg).
- Máy quay trận giữ góc toàn bàn lúc cõng hoặc tách. Các phụ kiện chở quân do Unity tạo thêm khi cần. Số tam giác Blender không bao gồm phụ kiện, sàn hoặc hành khách trên cùng ô. Đối chiếu thủ công độ hở giữa chân và ghế vì phép đo mặt sàn Blender chỉ đo đỉnh thấp nhất của nhân vật trong không gian cục bộ.
- [Chuyển động](motion.webm) và [phương tiện](fleet.webm) không có tiếng. [Hoạt cảnh ăn quân](actions.webm) và [vận chuyển](transport.webm) có âm thanh. Đo theo mốc WebM, video vận chuyển đạt 30,01 FPS trong 27,66 giây, video ăn quân đạt 29,82 FPS trong 54,89 giây. Video nhân vật đạt 29,96 FPS, video phương tiện đạt 30,07 FPS. Đoạn phụ review.webm gồm cảnh chuyển giữa môi trường và mẫu trưng bày, đạt 25,33 FPS với một khoảng ngắt tới 2,13 giây. Dùng bốn đoạn chính để đánh giá độ mượt.
- [Điểm bám](gestures.json) đo độ lệch giữa hai điểm hẹn của bàn tay và đạo cụ trong từng khung Blender. Bỏ qua tay đang thực hiện cử chỉ ở giữa Signal và Lob. Sai số trong các khung có ràng buộc dưới 0,1 mm. [Kiểm tra áo](cloth.json) lấy mẫu 152 tư thế trên bốn nhân vật, không tìm thấy cặp tam giác giao nhau giữa đạo cụ và phần tay áo, thân áo đã chọn. Chỉ xét các tam giác có cả ba đỉnh cùng nhóm kiểm tra theo trọng số xương lớn nhất. Không xét ngón tay, biên giữa nhóm hoặc nội suy trong Unity. Dùng Blender với `Tools/check_gestures.py` và `Tools/check_cloth.py` để chạy lại.
- [Đo tiếp đất](motion.json) trên lưới LOD0 sau khi áp dụng xương trong Blender. Mỗi mẫu có 97 khung Idle, 97 khung Signal, 25 khung Travel, 49 khung Burst, 49 khung Lob, 41 khung Climb, 73 khung Ride và 31 khung Fall, tính cả hai đầu. Tất cả 1.848 mẫu đo có điểm thấp nhất cách sàn không quá 1 mm. Phép đo găng tay loại riêng lưới đạo cụ vẫn gắn vào cổ tay. Ở khung cuối khi ngã, điểm thấp nhất của lưng hoặc ba lô, hai bàn chân và hai găng tay được đo riêng với giới hạn 4 mm. Xem [bảng 24 tư thế](poses.png) dựng bằng Blender với `-P Tools/vn_sheet.py -- poses`. Bốn chu kỳ lặp có sai lệch đỉnh đầu và cuối dưới 0,1 mm. Kiểm tra này chưa đo trượt ngang, va chạm giữa quần áo và cơ thể hoặc sai số nội suy sau nén trong Unity.
- [Biên bản chuyển động FBX](acting.json) kiểm tra 17 khớp ở từng mẫu khi nhận lệnh. Đo ma trận cục bộ để tránh nhầm chuyển động của đầu hoặc thân với chuyển động nét mặt và ngón tay. Chạy Blender với `-P Tools/check_acting.py` để kiểm tra lại.
- Công cụ kiểm tra lưới dùng ngưỡng khoảng cách mặt 0,05 mm cho chi tiết mí mắt và đường may trên người, 1 mm cho các mẫu còn lại. Báo cáo lưu ngưỡng của từng mẫu. Có thể chạy lại bằng Blender với `Tools/vn_qa.py` và `Tools/check_motion.py`. Chạy `node Tools/check_review.cjs` để kiểm tra ảnh và giải mã năm video, kiểm tra kênh âm thanh của bản quay hành động và thử tốc độ 0,5×.

Bản Unity 6000.3.30f1 WebGL 2, Windows, GPU GTX 1060. Các số đo trong chrome.json và msedge.json do Playwright thu khi chạy trên trình duyệt cài trên máy. Dùng trường measurements.metrics.fps của Unity để đọc tốc độ game. Trường measurements.fps riêng đo nhịp callback JavaScript của trang.

| Kiểm tra | Chrome | Edge |
|---|---:|---:|
| Bàn cờ sau một lượt AI, 1920 × 1080 | 104,1 FPS | 75,8 FPS |
| Bộ nhớ WASM đang sử dụng | 165,6 MB | 165,6 MB |
| Đến menu trong phiên thử | 5,1 giây | 7,0 giây |
| Lỗi thao tác hoặc exception do smoke test ghi nhận | 0 | 0 |

Các phiên thử tự động có thời gian lấy mẫu khoảng 4 giây trên bàn tĩnh. Máy cũng chạy các tác vụ kiểm thử khác trong phiên đo. Đây chưa phải đo tải dài, chạy trên toàn bộ cấu hình hoặc cận cảnh liên tục. Số đo này không dùng để xếp hạng trình duyệt. Unity có ghi cảnh báo shader phụ trợ URP trên WebGL. Các ảnh chrome-*.png và msedge-*.png được chụp từ bản build thực tế.

## Kiểm tra luồng

- Hai trình duyệt đã thử vào trận 38 quân, đi một nước, chờ máy phản hồi, lưu thủ công và tự động, tải lại trang, tiếp tục, đầu hàng, xem lại, mở trưng bày, thực hiện bài hướng dẫn và chơi chiến thuật tại máy.
- Lượt Chrome riêng sau sửa gợi ý chạy bằng giao diện tiếng Anh, thực hiện đúng 8 bài và 12 thế cờ, nạp hai file JSON và tua đến kết quả cuối, mở tuần tự 121 mẫu, kiểm tra nút bay một vòng chỉ hiện trên 11 mẫu Không quân, chạy và bỏ qua hoạt cảnh của cả 121 mẫu. Xem interaction.json. Bài thử sử dụng thông tin nước giải có sẵn trong từng bài. Chưa đánh giá độ khó hay độ đa dạng với người chơi thật.
- Biên bản VN-01 của lõi C# ghi nhận kiểm tra thế cờ, chiếu hết, địa hình, tách nhóm, sát thương, lượt, AI hợp lệ, lặp thế và replay. 100 trận mỗi bộ luật. Cổ điển có 1 thắng Đỏ, 1 thắng Xanh và 98 hòa. Chiến thuật có 43 thắng Đỏ, 36 thắng Xanh và 21 hòa. Không trận nào vượt giới hạn thử 1.200 lệnh. Kiểm thử hỗn hợp dùng Quick cùng tìm kiếm Thường giới hạn 150 ms ở một số lượt đầu, giảm ngẫu nhiên sau lệnh 45 và xóa danh sách tránh lặp của AI từ lệnh 90. Chưa đo sức mạnh thi đấu của ba cấp độ. Khi thử chiến lược tránh lặp kéo dài, nhiều ván cổ điển chưa kết thúc ở giới hạn kiểm thử.
- ZIP nội bộ gồm 11 bundle, hai ván mẫu, 183 file âm thanh, mã giao diện và build Unity. Xem content.json để biết dung lượng. Dữ liệu lõi chưa tính gói quốc gia và âm thanh theo yêu cầu.

## Phương tiện VN-06

- [Kiểm tra FBX](fleet.json) xác nhận sáu tệp có các điểm phát hiệu ứng và 145 khung hình tính cả hai đầu. Kiểm tra ba LOD cùng gắn đúng khớp, so khớp ma trận ở hai đầu chu kỳ và đo góc quay liên tục của Phòng không. Chạy Blender với `-P Tools/check_fleet.py`.
- [Video phương tiện](fleet.webm) thu từ WebGL, 1440 × 900, khoảng 31 giây. Dùng `node Tools/motion-vn.cjs --fleet --film-only` để ghi lại. Động tác lượn tròn của máy bay do Unity thực hiện trong trưng bày. Khói và vệt khí được vẽ bằng lưới hiệu ứng chung.
- Các [ảnh tĩnh](vn) có hai pha của từng phương tiện tại một góc cố định và một ảnh máy bay trong vòng lượn. Không đặt thời gian chụp cố định theo khung của Blender.

## Kiểm tra hoạt cảnh

- [Video từ WebGL](review.webm) ghi ở 1280 × 720 trong Chrome bằng Tools/review.cjs. [Bờ sông](shore.png), [tre và đá](grove.png), [không quân](launch.png), [phòng không](salvo.png), [vụ nổ](burst.png), [mặt biển](tide.png) và [Công binh](kit.png) được chụp trong cùng phiên. Xem [giữa chuyển động](knees.png) và [khi tiếp đất](settle.png) để kiểm tra tư thế ngã.
- review.json ghi lại sự kiện và thay đổi tọa độ bàn cờ do camera. Bài 7 có sát thương nhưng quân còn sống và bài 0 di chuyển giữ nguyên góc nhìn. Bài 4 loại phương tiện và bài 1 loại người chuyển cận cảnh. Khi tắt camera điện ảnh, bài 4 giữ nguyên góc nhìn.
- Đã kiểm tra bỏ qua hoạt cảnh khi dùng mức đồ họa thấp, trở lại trưng bày, không phát sinh bản lưu tự động. Các đoạn quay dùng mẫu Việt Nam. Chưa đánh giá từng khung hình của mọi quốc gia.
- Bản sơ bộ từng có mép nước ở chân trời, dải bờ sông thẳng và hiệu ứng lửa bị cắt ngang. Ảnh và video đính kèm ghi bản đã chỉnh sửa.

## Hình ảnh và giới hạn

- 121 file Blender và 121 FBX. Mỗi mẫu có 3 mức chi tiết và rig. 44 nhân vật có Idle, Signal, Travel, Burst, Lob, Fall, Climb và Ride. 77 mẫu còn lại có Scene. reimport.json ghi kiểm tra dữ liệu FBX. Hai bảng roster-0 và roster-2 ghi lại đợt dựng hình trước khi bổ sung phụ kiện. Các mẫu có tệp độc lập nhưng chia sẻ thiết kế tạo hình và chuyển động theo nhóm.
- Đã sửa lỗi hình học cận cảnh trên Tư lệnh Việt Nam. Báo cáo cũ commander.json ghi UV chồng có chủ đích khi dùng atlas bảng màu và hai cặp mặt khuất. Báo cáo VN-04 ở đầu trang thay thế kết quả cũ cho bộ Việt Nam.
- Hình ảnh hiện thiên về mô hình cách điệu. Hoạt cảnh, hiệu ứng, biểu cảm, âm thanh tổng hợp và địa hình còn cần trau chuốt. Chưa có tự làm mờ vật che khuất. Chưa xác nhận toàn bộ luật nâng cao hoặc các tình huống không mô tả hết trong tài liệu cộng đồng.
