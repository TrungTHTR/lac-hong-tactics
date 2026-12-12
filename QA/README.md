# Lạc Hồng · VN-01 · Kiểm thử nội bộ ngày 12/12/2026

- [Bảng mẫu cận](vietnam-0.png) và [mẫu toàn bàn](vietnam-2.png) dựng từ Blender. [Ảnh WebGL](vn) và [báo cáo](vn/report.json) chụp qua đường dẫn review, chọn lần lượt 11 mẫu, đổi góc, kiểm tra không ghi ván trong phòng trưng bày và đếm 38 quân khi bắt đầu trận.
- Cả 11 lưới LOD0 Việt Nam ở tư thế nghỉ qua kiểm tra game của blender-asset-qa. Không còn lỗi mặt trùng nhấp nháy hoặc chi tiết rời do công cụ phát hiện. Các cảnh báo còn lại được lưu trong [vietnam-models.json](vietnam-models.json). LOD0 có 2.604–15.696 tam giác, LOD2 có 252–1.880 tam giác. Một số mẫu đơn giản thấp hơn dự kiến 15.000 tam giác cận cảnh. Giữ chúng để duyệt hình trước khi thêm chi tiết.
- Gói Việt Nam 5.637.028 byte, lõi WebGL và giao diện 14.475.188 byte theo [content.json](content.json). Gói quốc gia không bao gồm atlas DongSon nằm trong Resources của Unity.

Bản Unity 6000.3.30f1 WebGL 2, Windows, GPU GTX 1060. Các số đo trong chrome.json và msedge.json do Playwright thu khi chạy trên trình duyệt cài trên máy. Dùng trường measurements.metrics.fps của Unity để đọc tốc độ game. Trường measurements.fps riêng đo nhịp callback JavaScript của trang.

| Kiểm tra | Chrome | Edge |
|---|---:|---:|
| Bàn cờ sau một lượt AI, 1920 × 1080 | 111,1 FPS | 106,1 FPS |
| Bộ nhớ WASM đang sử dụng | 126,0 MB | 126,0 MB |
| Đến menu trong phiên thử | 5,1 giây | 5,9 giây |
| Lỗi thao tác hoặc exception do smoke test ghi nhận | 0 | 0 |

Các phiên thử tự động có thời gian lấy mẫu khoảng 4 giây trên bàn tĩnh. Đây chưa phải đo tải dài, chạy trên toàn bộ cấu hình hoặc cận cảnh liên tục. Không so sánh trực tiếp với phiên biên dịch đồng thời. Unity có ghi cảnh báo shader phụ trợ URP trên WebGL. Các ảnh chrome-*.png và msedge-*.png được chụp từ bản build thực tế.

## Kiểm tra luồng

- Hai trình duyệt đã thử vào trận 38 quân, đi một nước, chờ máy phản hồi, lưu thủ công và tự động, tải lại trang, tiếp tục, đầu hàng, xem lại, mở trưng bày, thực hiện bài hướng dẫn và chơi chiến thuật tại máy.
- Lượt Chrome riêng sau sửa gợi ý chạy bằng giao diện tiếng Anh, thực hiện đúng 8 bài và 12 thế cờ, nạp hai file JSON và tua đến kết quả cuối, mở tuần tự 121 mẫu, chạy và bỏ qua hoạt cảnh của 11 loại quân Việt Nam. Xem interaction.json. Bài thử sử dụng thông tin nước giải có sẵn trong từng bài. Chưa đánh giá độ khó hay độ đa dạng với người chơi thật.
- Lõi C# qua kiểm tra thế cờ, chiếu hết, địa hình, tách nhóm, sát thương, lượt, AI hợp lệ, lặp thế và replay. 100 trận mỗi bộ luật. Cổ điển có 1 thắng Đỏ, 1 thắng Xanh và 98 hòa. Chiến thuật có 43 thắng Đỏ, 36 thắng Xanh và 21 hòa. Không trận nào vượt giới hạn thử 1.200 lệnh. Kiểm thử hỗn hợp dùng Quick cùng tìm kiếm Thường giới hạn 150 ms ở một số lượt đầu, giảm ngẫu nhiên sau lệnh 45 và xóa danh sách tránh lặp của AI từ lệnh 90. Chưa đo sức mạnh thi đấu của ba cấp độ. Khi thử chiến lược tránh lặp kéo dài, nhiều ván cổ điển chưa kết thúc ở giới hạn kiểm thử.
- ZIP nội bộ gồm 11 bundle, hai ván mẫu, 183 file âm thanh, mã giao diện và build Unity. Xem content.json để biết dung lượng. Dữ liệu lõi chưa tính gói quốc gia và âm thanh theo yêu cầu.

## Kiểm tra hoạt cảnh

- [Video từ WebGL](review.webm) ghi ở 1280 × 720 trong Chrome bằng Tools/review.cjs. [Bờ sông](shore.png), [tre và đá](grove.png), [không quân](launch.png), [phòng không](salvo.png), [vụ nổ](burst.png), [mặt biển](tide.png) và [Công binh](kit.png) được chụp trong cùng phiên. Xem [giữa chuyển động](knees.png) và [khi tiếp đất](settle.png) để kiểm tra tư thế ngã.
- review.json ghi lại sự kiện và thay đổi tọa độ bàn cờ do camera. Bài 7 có sát thương nhưng quân còn sống và bài 0 di chuyển giữ nguyên góc nhìn. Bài 4 loại phương tiện và bài 1 loại người chuyển cận cảnh. Khi tắt camera điện ảnh, bài 4 giữ nguyên góc nhìn.
- Đã kiểm tra bỏ qua hoạt cảnh khi dùng mức đồ họa thấp, trở lại trưng bày, không phát sinh bản lưu tự động. Các đoạn quay dùng mẫu Việt Nam. Chưa đánh giá từng khung hình của mọi quốc gia.
- Bản sơ bộ từng có mép nước ở chân trời, dải bờ sông thẳng và hiệu ứng lửa bị cắt ngang. Ảnh và video đính kèm ghi bản đã chỉnh sửa.

## Hình ảnh và giới hạn

- 121 file Blender và 121 FBX. Mỗi mẫu có 3 mức chi tiết và rig. 44 nhân vật có Travel và Fall, 77 mẫu còn lại có Scene. reimport.json ghi kiểm tra dữ liệu FBX. Hai bảng roster-0 và roster-2 ghi lại đợt dựng hình trước khi bổ sung phụ kiện. Các mẫu có tệp độc lập nhưng chia sẻ thiết kế tạo hình và chuyển động theo nhóm.
- Đã sửa lỗi hình học cận cảnh trên Tư lệnh Việt Nam. Báo cáo cũ commander.json ghi UV chồng có chủ đích khi dùng atlas bảng màu và hai cặp mặt khuất. Đợt VN-01 đã thay mô hình cũ, xem báo cáo mới ở đầu trang.
- Hình ảnh hiện thiên về mô hình cách điệu. Hoạt cảnh, hiệu ứng, biểu cảm, âm thanh tổng hợp và địa hình còn cần trau chuốt. Chưa có tự làm mờ vật che khuất. Chưa xác nhận toàn bộ luật nâng cao hoặc các tình huống không mô tả hết trong tài liệu cộng đồng.
