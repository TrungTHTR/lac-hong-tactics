# VN-15A · Review học thuyết quốc gia

[Thử 10 lệnh trên máy đang chạy](http://127.0.0.1:8765/?review=15a) · [Chọn trận](setup.jpg) · [Tình huống mẫu](library.jpg) · [So sánh độ bền](target.jpg) · [Điều khiển cảm ứng](touch-board.jpg)

Mở một tình huống, chọn **Xem gần** nếu cần, rồi bấm nút vàng. Mỗi tình huống lấy nguyên chuỗi lệnh trước đó của một ván AI. Unity xác thực lại các lệnh, người xem kích hoạt lệnh cuối. Có thể xem lại, đổi tình huống hoặc thoát về menu. Ví dụ không ghi đè ván tự lưu. Bật giọng nói và âm lượng để nghe mười câu thoại tổng hợp eSpeak NG. Các câu này cần người thông thạo ngôn ngữ nghe duyệt thêm.

| Quốc gia | Nội tại | Ảnh lệnh chính | Ảnh dự phòng |
|---|---|---|---|
| Việt Nam | Bám trụ | [Giữ tuyến](order-0-1.jpg) | [Đào hố cá nhân](order-0-2.jpg) |
| Hoa Kỳ | Quan sát ban đêm | [Cửa sổ bay](order-1-1.jpg) | [Tiền sát](order-1-2.jpg) |
| Liên Xô | Giáp trước | [Đà tiến](order-2-1.jpg) | [Kéo pháo](order-2-2.jpg) |
| Đức | Gia cố móng | [Tuyến chắn](order-4-1.jpg) | [Giữ chốt](order-4-2.jpg) |
| Nhật Bản | Bám bờ | [Đổ bộ nhanh](order-7-1.jpg) | [Rời xe](order-7-2.jpg) |

## Kết quả thử cân bằng

Mỗi mức chạy 10 cặp quốc gia khác nhau theo cả hai chiều trên mỗi bản đồ. Mỗi hạt giống có thêm một ván đối chứng VN-14 tắt học thuyết. [Dễ](easy.csv) dùng 100 bản đồ, [Thường](normal.csv) dùng 10 và [Khó](hard.csv) dùng 5. Tổng 2.300 ván đối đầu và 115 ván đối chứng, đều phân thắng bại trong tối đa 809 lệnh. Không tính trùng những lần chạy thử ngắn hơn. Kết quả bên dưới chỉ dùng các ván đối đầu.

| Quốc gia | Dễ / 800 | Thường / 80 | Khó / 40 | Tổng thắng / 920 | Trận có cơ hội dùng ít nhất một nhánh | Số lệnh chính / dự phòng |
|---|---:|---:|---:|---:|---:|---:|
| Việt Nam | 403 | 44 | 26 | 473 (51,4%) | 917 | 1 / 303 |
| Hoa Kỳ | 409 | 45 | 25 | 479 (52,1%) | 920 | 251 / 440 |
| Liên Xô | 403 | 32 | 16 | 451 (49,0%) | 883 | 204 / 484 |
| Đức | 417 | 45 | 26 | 488 (53,0%) | 920 | 347 / 862 |
| Nhật Bản | 368 | 34 | 7 | 409 (44,5%) | 83 | 4 / 24 |

**Đọc kết quả.** Hai phe dùng cùng mức tìm kiếm. Hạt ngẫu nhiên của AI phụ thuộc bản đồ và chỉ số lệnh. Mức Thường và Khó có ngân sách thời gian rộng để đo hành vi tìm kiếm, không đại diện tốc độ trên thiết bị. Kết quả gộp thiên về Dễ. Mỗi cặp chỉ có 10 ván ở mức Khó. Chưa kiểm thử người đấu người về cân bằng và chưa có kết luận thống kê về sức mạnh quốc gia. Dữ liệu CSV dùng mã kết quả 1 cho Đỏ, 2 cho Xanh, 3 cho hòa và 0 nếu hết ngân sách. Mã quốc gia lần lượt là 0, 1, 2, 4, 7.

### Ma trận thắng ở mức Dễ

Đọc theo hàng. Mỗi ô có 200 ván đổi phe trên cùng 100 bản đồ.

| Phe | VN | US | SU | DE | JP |
|---|---:|---:|---:|---:|---:|
| VN | — | 54,5% | 46,5% | 48,5% | 52,0% |
| US | 45,5% | — | 52,5% | 54,0% | 52,5% |
| SU | 53,5% | 47,5% | — | 48,5% | 52,0% |
| DE | 51,5% | 46,0% | 51,5% | — | 59,5% |
| JP | 48,0% | 47,5% | 48,0% | 40,5% | — |

## Đề nghị review trước khi điều chỉnh

1. Nhật Bản có cơ hội kích hoạt trong 9,0% số ván. So sánh AI hiện tại với AI chỉ ghép khi dự kiến có bãi xuống quân hữu ích. Nếu người chơi cũng khó dùng, thử cho Dân quân rời tàu đi chéo theo điều kiện đã duyệt lại. Chưa mở rộng luật.
2. Việt Nam chỉ sửa tăng cường một lần trong cả loạt. Thử thêm thế tranh cầu bắt buộc và đo số lần có công trình thiếu ít nhất 3 độ bền cạnh Công binh khi thẻ sẵn sàng. Số liệu hiện có chỉ ghi cơ hội của hai nhánh gộp chung.
3. Đức thắng 119/200 ván trước Nhật ở mức Dễ. Giữ nguyên thông số cho đến khi tách được ảnh hưởng từ AI ghép quân, nội tại và hồi chiêu.
4. Xem lại giọng tổng hợp, độ rõ VFX trên bàn rộng, nút kích hoạt cạnh lựa chọn lệnh thường và cách thông báo hồi chiêu.

## Chạy lại

- Dùng `Tools/build.ps1`, khởi động `python Tools/serve.py`. Chạy `node Tools/vn15a.cjs` và `node Tools/vn15-touch.cjs` với Chrome. Đã kiểm tra cả 10 hoạt cảnh, đúng tệp thoại có thời gian phát tăng, chọn lệnh xây, nạp lại, tua replay và tiếp tục sau lượt máy. Cảm ứng mô phỏng 844 × 390. Chưa thử trên điện thoại thật.
- Chạy `$env:POSITIONS_ONLY='1'; dotnet run --project Checks -c Release`. Các bài kiểm tra năm nội tại, mười nhánh, hồi chiêu, chặn tách quân, lệnh giả, replay và kiểm tra hồi quy trước đó đã qua.
- Đặt `VN15_SERIES` bằng số bản đồ và `VN15_LEVEL` bằng 0, 1 hoặc 2 trước khi chạy Checks để xuất CSV. Mỗi ván dùng bộ sinh nước hợp lệ và hàm kiểm tra lệnh của game. Không đặt `VN15_EXAMPLES` khi đo cân bằng.
- Các ví dụ trong Web/pilot-examples.js được lấy từ lần chạy riêng với `VN15_SERIES=61`, `VN15_LEVEL=0`, `VN15_EXAMPLES=1`. Chuỗi lệnh đặt trong QA/tmp theo mã nước và nhánh. Unity dựng lại trạng thái từ bản ghi v6.
