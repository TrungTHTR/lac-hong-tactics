# VN-15B · Kiểm tra AI sau khi thay đổi cách chuẩn bị thế cờ

## Đối chiếu trên cùng bản đồ

Giữ nguyên luật, chỉ số và hồi chiêu. Chạy lại tất cả cặp có Ấn Độ hoặc Israel trong bộ thử gốc, gồm cả các trận cùng nước. Đối chiếu từng khóa phiên bản, bản đồ, phe và hạt AI với [bản trước](BALANCE.md). Mỗi dòng dưới đây chỉ tính các ván khác quốc gia. Điểm tính một cho thắng, nửa cho hòa. Lượt dùng là số lệnh đã thực hiện, một ván có thể dùng nhiều lần.

| Mức | Năng lực | Số ván mỗi lần | Lượt dùng trước → sau | Điểm trước → sau |
|---|---|---:|---:|---:|
| [Dễ](paired-easy.csv) | Đường sườn núi | 2000 | 0 → 9 | 50,35% → 49,6% |
| [Dễ](paired-easy.csv) | Phá chốt | 2000 | 0 → 4 | 49,2% → 49,2% |
| [Thường](paired-normal.csv) | Đường sườn núi | 100 | 0 → 0 | 51% → 44% |
| [Thường](paired-normal.csv) | Phá chốt | 100 | 0 → 0 | 46% → 46% |
| [Khó](paired-hard.csv) | Đường sườn núi | 60 | 0 → 0 | 55% → 50% |
| [Khó](paired-hard.csv) | Phá chốt | 60 | 0 → 0 | 36,67% → 36,67% |

4536 ván, Đỏ thắng 2369, Xanh thắng 2167, hòa 0. Ván dài nhất có 880 lệnh.

Mẫu Thường và Khó nhỏ hơn Dễ. Tần suất thấp của hai lệnh chưa đủ để suy ra hiệu quả khi kích hoạt.

## Kiểm tra độc lập ở mức Dễ

[100 bản đồ mới, hạt 201–300](fresh.csv). Mỗi cặp giữ nguyên bản đồ và hạt AI khi đổi phe. Cột cơ hội đếm số ván có ít nhất một nhánh hợp lệ. Mỗi nước đấu 2.000 ván khác quốc gia, chưa tính nhóm đối chứng và các trận cùng nước.

| Quốc gia | Điểm | Lượt chính | Lượt dự phòng | Ván có cơ hội |
|---|---:|---:|---:|---:|
| Việt Nam | 50,7% | 1304 | 612 | 1999 |
| Hoa Kỳ | 50,65% | 467 | 1030 | 2000 |
| Liên Xô | 49,45% | 515 | 848 | 1892 |
| Anh | 46,2% | 825 | 3397 | 2000 |
| Đức | 50,2% | 834 | 2128 | 2000 |
| Pháp | 50,75% | 362 | 332 | 2000 |
| Trung Quốc | 52,55% | 419 | 963 | 1844 |
| Nhật Bản | 48,7% | 2 | 28 | 48 |
| Hàn Quốc | 51,25% | 210 | 842 | 2000 |
| Ấn Độ | 48,9% | 14 | 226 | 375 |
| Israel | 50,65% | 71 | 2 | 91 |

Kết quả theo nhóm

- Đấu chéo · 11000 ván, Đỏ thắng 5585, Xanh thắng 5415, hòa 0. Ván dài nhất có 980 lệnh.
- Cùng quốc gia · 2200 ván, Đỏ thắng 1139, Xanh thắng 1061, hòa 0. Ván dài nhất có 758 lệnh.
- Tắt học thuyết · 11000 ván, Đỏ thắng 5808, Xanh thắng 5192, hòa 0. Ván dài nhất có 1100 lệnh.

## Kiểm tra bổ sung ở mức Thường và Khó

Các ván có Ấn Độ hoặc Israel trên hạt 201–220 ở mức Thường và 201–210 ở mức Khó. Mỗi dòng loại các trận cùng quốc gia. Không gộp tỷ lệ giữa các mức.

| Mức | Quốc gia | Số ván | Điểm | Lượt chính | Lượt dự phòng |
|---|---|---:|---:|---:|---:|
| [Thường](extra-normal.csv) | Ấn Độ | 400 | 49% | 5 | 45 |
| [Thường](extra-normal.csv) | Israel | 400 | 53,75% | 16 | 0 |
| [Khó](extra-hard.csv) | Ấn Độ | 200 | 51,5% | 2 | 19 |
| [Khó](extra-hard.csv) | Israel | 200 | 55,5% | 6 | 0 |

Tổng ba loạt mới · 29996 ván, Đỏ thắng 15578, Xanh thắng 14418, hòa 0. Ván dài nhất có 1100 lệnh.

## Cách chạy lại

Dựng bằng `dotnet build Checks -c Release`. Trong từng phiên riêng, gọi `dotnet Checks/bin/Release/net11.0/Tests.dll` và ghi đầu ra CSV vào thư mục này.

- Đối chiếu đặt `VN15_ACTIVE=1`, `VN15_PAIRS=0-9,0-10,1-9,1-10,2-9,2-10,3-9,3-10,4-9,4-10,5-9,5-10,6-9,6-10,7-9,7-10,8-9,8-10,9-9,9-10,10-10`. Đặt lần lượt `VN15_LEVEL` và `VN15_SERIES` bằng 0 và 100, 1 và 5, 2 và 3 cho các tệp paired-easy, paired-normal, paired-hard.
- Loạt mới chỉ đặt `VN15_FIRST_SEED=201`, `VN15_SERIES=100` và `VN15_LEVEL=0`. Lưu vào fresh.csv.
- Loạt bổ sung dùng cùng bộ lọc cặp và phiên bản của loạt đối chiếu, đặt thêm `VN15_FIRST_SEED=201`. Chọn mức 1 với 20 bản đồ và mức 2 với 10 bản đồ. Lưu thành extra-normal.csv và extra-hard.csv.
- Chạy `python Tools/recheck15b.py` để xác nhận các khóa, kết quả và tạo bảng.
