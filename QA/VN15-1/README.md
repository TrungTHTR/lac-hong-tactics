# VN-15-1 · Kiểm tra sau cân bằng

Bản 2 dùng luật thế chỗ mới. So sánh cùng 100 bản đồ [Dễ](easy.csv), 10 [Thường](normal.csv), 5 [Khó](hard.csv) và cùng cách đổi phe với [bản thử đầu](../VN15A/). Mỗi mức gồm 20 trận đấu chéo và một ván tắt học thuyết trên mỗi bản đồ. Cả 2.415 ván kết thúc, gồm 115 đối chứng. Không dùng kết quả đối chứng để tính tỷ lệ thắng từng quốc gia.

| Phe | Thắng Dễ / 800 | Thắng Thường / 80 | Thắng Khó / 40 | Tổng thắng / 920 | Lệnh chính / dự phòng |
|---|---:|---:|---:|---:|---:|
| Việt Nam | 394 | 39 | 17 | 450 | 534 / 335 |
| Hoa Kỳ | 435 | 38 | 21 | 494 | 262 / 494 |
| Liên Xô | 373 | 43 | 22 | 438 | 233 / 340 |
| Đức | 396 | 42 | 21 | 459 | 360 / 1036 |
| Nhật Bản | 402 | 38 | 19 | 459 | 6 / 12 |

Công binh Việt Nam có thể gia cố một lần khi công trình đủ độ bền. AI đã dùng Giữ tuyến thường xuyên hơn. Đức giữ nguyên chỉ số. AI Nhật Bản kiểm tra ô xuống trước khi ưu tiên ghép quân, giảm đuổi theo phương tiện thiếu bãi đáp. Chỉ 31/920 ván có cơ hội dùng một trong hai nhánh. Chưa thể kết luận đổ bộ chéo tác động thế nào đến tỷ lệ thắng. Số liệu gộp chủ yếu là AI Dễ.

Các bài kiểm tra riêng bao gồm hai đầu cầu chung độ bền, ngăn gia cố chồng, giới hạn sửa chữa, đổ bộ chéo qua hai ô trống và đường chéo bị chặn. Bản cài ngoại tuyến dùng Unity WebGL, Android 0.15.1-preview (15001), Windows x64.

## Luật bắt quân · bản 2

- [Kiểm thử .NET](regression.txt) gồm lệnh thế chỗ, quân chắn, bờ biển, đồn trú, chiếu, hồi phục ván cũ và 400 ván hồi quy. Loạt 400 ván dùng bộ chọn nước nhanh sau giai đoạn mở đầu, tách khỏi giải học thuyết. Cổ điển hòa 98/100, Tối giản hòa 100/100 trong phép thử nhanh này. Đây là hạn chế của bộ tự đấu, chưa đại diện cho tỷ lệ hòa của người chơi.
- [Chrome WebGL](interaction.json) hoàn tất 16 bài huấn luyện, 28 thế cờ, 121 lượt xem mẫu và hoạt cảnh, nạp lại hai ván lưu cũ. Chạy `node Tools/verify-content.cjs` khi đang mở máy chủ 8765.
- [Học viện trên máy tính](academy-13.jpg) và [khung cảm ứng](academy-13-touch.jpg) phát 15 chương ở bố cục tiếng Việt và tiếng Anh. Đoạn phim có phụ đề tiếng Việt. Chạy `node Tools/verify-academy.cjs`. [Kiểm tra định dạng](media.json) gồm 15 video và 11 ảnh quân.
- `dotnet build Rooms -c Release` rồi `python Tools/check-captures.py` kiểm tra trực tiếp phòng IP trên localhost. Lệnh không chiến tại chỗ bị từ chối. Thế chỗ hợp lệ sau khi khởi động lại máy chủ và đọc SQLite.
- Cả hai gói dùng WebGL ngoại tuyến. Bản Android giữ mã 15001 của VN-15-1. Các kiểm tra cảm ứng dùng trình duyệt mô phỏng.
