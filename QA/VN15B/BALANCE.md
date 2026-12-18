# VN-15B · Đối đầu AI

Chạy bằng `VN15_SERIES` và `VN15_LEVEL` với [bộ thử](../../Checks/DoctrineTests.cs). [Dễ](easy.csv) dùng 100 bản đồ, [Thường](normal.csv) dùng 5 và [Khó](hard.csv) dùng 3. Mỗi bản đồ có 110 ván đổi phe giữa 55 cặp, 22 ván cùng quốc gia và 110 ván tắt học thuyết v5, cùng hạt ngẫu nhiên cho mỗi cặp. Mỗi bên chỉ biết phần bàn cờ đã quan sát. Ngưỡng đầu là 1.200 lệnh. Một ván Dễ Liên Xô – Hàn Quốc trên bản đồ 97 được chạy lại với cùng hạt 1513420 và giới hạn 4.000, kết thúc ở lệnh 1.251. [Bản ghi](long-match.json) đã được kiểm tra nạp lại. Đổi phe giữ nguyên địa hình, thời tiết và hạt chọn nước.

Các cột tỷ lệ là điểm thắng cộng nửa điểm hòa, loại đối chứng và trận cùng quốc gia. Mỗi nước lần lượt có 2.000, 100 và 60 lượt đấu. Ba cột cuối tính riêng ở mức Dễ. Cơ hội là có ít nhất một lệnh đặc biệt hợp lệ. Tỷ lệ dùng tính theo số ván có cơ hội, không đo sức mạnh khi đã kích hoạt.

| Quốc gia | Dễ | Thường | Khó | Có cơ hội | Dùng khi có cơ hội | Lượt chính / dự phòng |
|---|---:|---:|---:|---:|---:|---:|
| Việt Nam | 49,5% | 44% | 50% | 99,85% | 61,39% | 1238 / 615 |
| Hoa Kỳ | 54,7% | 54% | 56,67% | 100% | 57,85% | 537 / 1064 |
| Liên Xô | 48,55% | 50% | 48,33% | 93,9% | 54,9% | 531 / 701 |
| Anh | 44,7% | 55% | 51,67% | 100% | 95,05% | 716 / 3331 |
| Đức | 52,05% | 46% | 45% | 100% | 87,4% | 831 / 2127 |
| Pháp | 50,9% | 50% | 55% | 100% | 33,3% | 393 / 349 |
| Trung Quốc | 52,05% | 52% | 55% | 92,2% | 61,5% | 395 / 1005 |
| Nhật Bản | 48% | 44% | 40% | 3,45% | 56,52% | 3 / 40 |
| Hàn Quốc | 50% | 58% | 56,67% | 100% | 46,85% | 246 / 851 |
| Ấn Độ | 50,35% | 51% | 55% | 17,2% | 61,05% | 0 / 220 |
| Israel | 49,2% | 46% | 36,67% | 4,65% | 70,97% | 71 / 0 |

## Sai lệch và nhóm đối chứng

- Đối đầu ở mức Dễ có 11000 ván. Đỏ thắng 5685, Xanh thắng 5315, hòa 0. Điểm bên đi trước đạt 51,68%.
- Trùng quốc gia ở mức Dễ có 2200 ván. Đỏ thắng 1135, Xanh thắng 1065, hòa 0. Điểm bên đi trước đạt 51,59%.
- Tắt học thuyết ở mức Dễ có 11000 ván. Đỏ thắng 5612, Xanh thắng 5388, hòa 0. Điểm bên đi trước đạt 51,02%.

## Cặp ngoài dải 45–55% ở mức Dễ

Khoảng tin cậy 95% dùng 2.000 lần lấy mẫu lại. Mỗi mẫu rút lại 100 bản đồ, luôn giữ cả hai ván đổi phe của một cặp trên cùng bản đồ. Điểm và khoảng tính theo nước đứng trước. Chưa hiệu chỉnh so sánh đồng thời 55 cặp.

| Cặp | Điểm | Khoảng 95% |
|---|---:|---:|
| Việt Nam / Hàn Quốc | 44% | 38,5% – 49,5% |
| Hoa Kỳ / Liên Xô | 58% | 51,5% – 65% |
| Hoa Kỳ / Đức | 57,5% | 52% – 63% |
| Hoa Kỳ / Ấn Độ | 60% | 54,5% – 66% |
| Liên Xô / Trung Quốc | 44% | 38,5% – 49,5% |
| Anh / Nhật Bản | 44,5% | 37,5% – 52% |
| Anh / Ấn Độ | 38% | 31,5% – 44% |
| Anh / Israel | 44,5% | 38,5% – 50% |
| Đức / Nhật Bản | 58,5% | 52% – 65% |
| Pháp / Nhật Bản | 55,5% | 49,5% – 62% |

## Kiểm tra lại trên bản đồ 101–200

Chạy riêng từng cặp vượt ngưỡng trên [100 bản đồ mới](confirmation.csv) ở mức Dễ, 200 ván bật và 200 ván tắt học thuyết mỗi cặp. Không gộp loạt này vào bảng xếp hạng chung. Cột chênh lệch so với tắt thẻ tính cho cùng hạt bản đồ và hạt AI của từng cặp. Khoảng 95% tính trên 100 cặp đổi phe mới.

| Cặp | Lần đầu | Lần hai | Tắt thẻ | Chênh lệch điểm % | Khoảng 95% lần hai |
|---|---:|---:|---:|---:|---:|
| Việt Nam / Hàn Quốc | 44% | 51,5% | 50% | +1,5 | 46% – 57% |
| Hoa Kỳ / Liên Xô | 58% | 54,5% | 50% | +4,5 | 48,5% – 61% |
| Hoa Kỳ / Đức | 57,5% | 52,5% | 50% | +2,5 | 45,5% – 59% |
| Hoa Kỳ / Ấn Độ | 60% | 55% | 50% | +5,0 | 49% – 61% |
| Liên Xô / Trung Quốc | 44% | 49% | 50% | -1,0 | 43% – 55% |
| Anh / Nhật Bản | 44,5% | 50,5% | 50% | +0,5 | 44% – 57% |
| Anh / Ấn Độ | 38% | 49% | 50% | -1,0 | 42,5% – 55% |
| Anh / Israel | 44,5% | 48,5% | 50% | -1,5 | 42% – 55% |
| Đức / Nhật Bản | 58,5% | 51% | 50% | +1,0 | 44,5% – 57% |
| Pháp / Nhật Bản | 55,5% | 49% | 50% | -1,0 | 42,5% – 55% |

## Bốn cấu hình và nhịp dùng lệnh

Chạy riêng `VN15_AUDIT=10`, 11 nước × 10 bản đồ × 2 phe × 4 cấu hình. Mỗi nước gặp lần lượt 10 nước còn lại. Cả hai phe dùng cùng cấu hình. [Dữ liệu](layers.csv) ghi chi tiết lượt mưa, lệnh từ đồi và biển, số vòng lỡ cơ hội chính khi hồi, lần đầu có cơ hội và lần đầu dùng dự phòng. Một chu kỳ là 5 vòng tính từ vòng 1, tính cả chu kỳ cuối dang dở. Mỗi nước chỉ có 20 ván mỗi cấu hình, nên chỉ dùng để tìm tình huống cần thử thêm.

| Quốc gia | Tắt | Nội tại | Thêm chính | Đầy đủ | Chu kỳ trống / tổng | Trung vị vòng có cơ hội đầu | Vòng lỡ nhánh chính |
|---|---:|---:|---:|---:|---:|---:|---:|
| Việt Nam | 50% | 45% | 55% | 50% | 45 / 118 | 1.0 | 42 |
| Hoa Kỳ | 50% | 55% | 50% | 50% | 63 / 107 | 1.0 | 11 |
| Liên Xô | 50% | 40% | 40% | 25% | 78 / 112 | 4.5 | 2 |
| Anh | 50% | 45% | 30% | 35% | 31 / 111 | 1.0 | 14 |
| Đức | 50% | 50% | 55% | 65% | 28 / 112 | 1.0 | 92 |
| Pháp | 50% | 45% | 65% | 65% | 52 / 117 | 1.0 | 12 |
| Trung Quốc | 50% | 50% | 40% | 60% | 75 / 116 | 5 | 2 |
| Nhật Bản | 50% | 45% | 45% | 45% | 114 / 116 | 5 | 0 |
| Hàn Quốc | 50% | 50% | 50% | 60% | 40 / 97 | 1.0 | 1 |
| Ấn Độ | 50% | 50% | 45% | 60% | 100 / 110 | 11.5 | 0 |
| Israel | 50% | 45% | 60% | 50% | 106 / 107 | 29 | 2 |

Các nhóm dưới đây có thể trùng nhau. Lệnh đồi và biển tính theo ô xuất phát, mưa tính khi phe được thử có lượt trong mưa.

- Gặp mưa có 220 ván. Có 104 ván phe được xét dùng năng lực.
- Có lệnh trên đồi có 187 ván. Có 91 ván phe được xét dùng năng lực.
- Có lệnh trên biển có 220 ván. Có 104 ván phe được xét dùng năng lực.
- Trận ngắn dưới 60 lệnh có 1 ván. Có 0 ván phe được xét dùng năng lực.
