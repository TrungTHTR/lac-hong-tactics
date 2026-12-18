# VN-15-1 · Kiểm tra sau cân bằng

So sánh cùng 100 bản đồ [Dễ](easy.csv), 10 [Thường](normal.csv), 5 [Khó](hard.csv) và cùng cách đổi phe với [bản thử đầu](../VN15A/). Mỗi mức gồm 20 trận đấu chéo và một ván tắt học thuyết trên mỗi bản đồ. Cả 2.415 ván kết thúc, gồm 115 đối chứng. Không dùng kết quả đối chứng để tính tỷ lệ thắng từng quốc gia.

| Phe | Thắng Dễ / 800 | Thắng Thường / 80 | Thắng Khó / 40 | Tổng thắng / 920 | Lệnh chính / dự phòng |
|---|---:|---:|---:|---:|---:|
| Việt Nam | 405 | 47 | 21 | 473 | 581 / 312 |
| Hoa Kỳ | 399 | 44 | 22 | 465 | 256 / 466 |
| Liên Xô | 393 | 34 | 15 | 442 | 194 / 490 |
| Đức | 386 | 43 | 24 | 453 | 343 / 886 |
| Nhật Bản | 417 | 32 | 18 | 467 | 1 / 7 |

Công binh Việt Nam có thể gia cố một lần khi công trình đủ độ bền. AI đã dùng Giữ tuyến thường xuyên hơn. Đức giữ nguyên chỉ số. AI Nhật Bản kiểm tra ô xuống trước khi ưu tiên ghép quân, giảm đuổi theo phương tiện thiếu bãi đáp. Tỷ lệ thắng gộp của Nhật tăng, nhưng chỉ 20/920 ván có cơ hội dùng một trong hai nhánh. Chưa thể kết luận đổ bộ chéo là nguyên nhân tăng tỷ lệ thắng. Số liệu gộp chủ yếu là AI Dễ.

Các bài kiểm tra riêng bao gồm hai đầu cầu chung độ bền, ngăn gia cố chồng, giới hạn sửa chữa, đổ bộ chéo qua hai ô trống và đường chéo bị chặn. Bản cài ngoại tuyến dùng Unity WebGL, Android 0.15.1-preview (15001), Windows x64.
