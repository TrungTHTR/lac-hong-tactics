# Kiểm thử nội bộ ngày 12/12/2026

Bản Unity 6000.3.30f1 WebGL 2, Windows, GPU GTX 1060. Các số đo trong chrome.json và msedge.json do Playwright thu khi chạy trên trình duyệt cài trên máy. Dùng trường measurements.metrics.fps của Unity để đọc tốc độ game. Trường measurements.fps riêng đo nhịp callback JavaScript của trang.

| Kiểm tra | Chrome | Edge |
|---|---:|---:|
| Bàn cờ sau một lượt AI, 1920 × 1080 | 73,6 FPS | 77,5 FPS |
| Bộ nhớ WASM đang sử dụng | 84,1 MB | 84,1 MB |
| Đến menu trong phiên thử | 10,1 giây | 8,8 giây |
| Lỗi thao tác hoặc exception do smoke test ghi nhận | 0 | 0 |

Các phiên thử tự động có thời gian lấy mẫu khoảng 4 giây trên bàn tĩnh. Đây chưa phải đo tải dài, chạy trên toàn bộ cấu hình hoặc cận cảnh liên tục. Khi biên dịch đồng thời, một lần thử trước đó ghi nhận 45,9 FPS. Unity có ghi cảnh báo shader phụ trợ URP trên WebGL. Các ảnh chrome-*.png và msedge-*.png được chụp từ bản build thực tế.

## Kiểm tra luồng

- Hai trình duyệt đã thử vào trận 38 quân, đi một nước, chờ máy phản hồi, lưu thủ công và tự động, tải lại trang, tiếp tục, đầu hàng, xem lại, mở trưng bày, thực hiện bài hướng dẫn và chơi chiến thuật tại máy.
- Lượt Chrome riêng sau sửa gợi ý chạy bằng giao diện tiếng Anh, thực hiện đúng 8 bài và 12 thế cờ, nạp hai file JSON và tua đến kết quả cuối, mở tuần tự 121 mẫu. Xem interaction.json. Bài thử sử dụng thông tin nước giải có sẵn trong từng bài. Chưa đánh giá độ khó hay độ đa dạng với người chơi thật.
- Lõi C# qua kiểm tra thế cờ, chiếu hết, địa hình, tách nhóm, sát thương, lượt, AI hợp lệ, lặp thế và replay. 100 trận mỗi bộ luật. Cổ điển có 1 thắng Đỏ, 1 thắng Xanh và 98 hòa. Chiến thuật có 43 thắng Đỏ, 36 thắng Xanh và 21 hòa. Không trận nào vượt giới hạn thử 1.200 lệnh. Kiểm thử hỗn hợp dùng Quick cùng tìm kiếm Thường giới hạn 150 ms ở một số lượt đầu, giảm ngẫu nhiên sau lệnh 45 và xóa danh sách tránh lặp của AI từ lệnh 90. Chưa đo sức mạnh thi đấu của ba cấp độ. Khi thử chiến lược tránh lặp kéo dài, nhiều ván cổ điển chưa kết thúc ở giới hạn kiểm thử.
- ZIP nội bộ gồm 11 bundle, hai ván mẫu, 183 file âm thanh, mã giao diện và build Unity. Xem content.json để biết dung lượng. Dữ liệu lõi chưa tính gói quốc gia và âm thanh theo yêu cầu.

## Hình ảnh và giới hạn

- 121 file Blender và 121 FBX. Mỗi mẫu có 3 mức chi tiết, rig và một action chuyển động. Reimport.json ghi kiểm tra dữ liệu FBX. Hai bảng roster-0 và roster-2 xếp theo thứ tự quốc gia trong giao diện. Các mẫu có tệp độc lập nhưng chia sẻ thiết kế tạo hình và chuyển động theo nhóm.
- Đã sửa lỗi hình học cận cảnh trên Tư lệnh Việt Nam. Báo cáo commander.json ghi UV chồng có chủ đích khi dùng atlas bảng màu và hai cặp mặt khuất. Chỉ mẫu đại diện này được kiểm tra chuyên sâu bằng blender-asset-qa.
- Hình ảnh hiện thiên về mô hình cách điệu. Hoạt cảnh, hiệu ứng, biểu cảm, âm thanh tổng hợp và địa hình còn cần trau chuốt. Chưa có tự làm mờ vật che khuất. Chưa xác nhận toàn bộ luật nâng cao hoặc các tình huống không mô tả hết trong tài liệu cộng đồng.
