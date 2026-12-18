# VN-15B · Sáu học thuyết mới

[Mở Thao trường](http://127.0.0.1:8765/?review=15b) · [Video có thoại](Highlights.mp4) · [Kiểm thử sau cập nhật](RECHECK.md) · [Đối đầu AI trước cập nhật](BALANCE.md) · [Kiểm thử luật](regression.txt)

Chọn **Thử 22 năng lực** khi bật học thuyết trong Chiến thuật nâng cao. Để dùng đường dẫn WebGL cục bộ, chạy StartGame.bat ở thư mục dự án. Chọn một lệnh trong Thao trường, bấm **Xem gần**, rồi kích hoạt lệnh. Sau hoạt cảnh, bảng kết quả cho biết hiệu quả của lệnh, so sánh với lệnh thường khi có thể và gợi ý cách đối phó. Bấm **Thử I** hoặc **Thử II** để chuyển sang tình huống riêng của nhánh kia. [Xem ví dụ Pháp](debrief-5.jpg) · [Xem trên màn hình cảm ứng mô phỏng](debrief-touch-10.jpg). Thao trường tách riêng khỏi ván tự lưu.

| Quốc gia | Nội tại | I · Chủ động | II · Dự phòng |
|---|---|---|---|
| Anh | Hải đăng mở thêm ô biển thứ tư dọc tàu trống ban đêm | Hải trình dài cho tàu trống đi 5 ô biển theo cột thông suốt | Quan sát bờ tăng một ô nhìn cho Phòng không cảnh giới, tối đa 4 |
| Pháp | Đo đạc trận địa cho Pháo trên đồi thấy ô thứ tư theo hàng và cột ban ngày | Pháo công thành trừ 7 độ bền vật cản kề còn từ 6 | Dọn vật cản trừ 4 độ bền bao cát, bụi hoặc móng kề bằng Công binh |
| Trung Quốc | Giữ đầu cầu giảm 1 sát thương cảnh giới đầu mỗi vòng khi Bộ binh dừng ở ô hỗn hợp không có che chắn | Vượt bãi lầy bỏ phí bùn hoặc ngập nông khi bơi 2 ô | Mở đường cho Công binh trống đi 2 ô thẳng trên đất bằng khô cùng bờ |
| Hàn Quốc | Trực đêm cho Phòng không cảnh giới trên đất bằng thấy 3 ô ban đêm | Phản pháo dùng Tên lửa bắn tại chỗ bỏ 1 che chắn của Pháo hoặc Tên lửa đang thấy | Hỏa điểm cộng 1 ô nhìn cho Pháo cảnh giới, tối đa 3 |
| Ấn Độ | Quan sát sườn giúp Dân quân trên đồi thấy ô thứ ba theo đường chéo ban đêm | Đường sườn núi đi chéo 2 ô từ đồi trên đất khô cùng bờ, không cắt góc núi | Qua hào bỏ phí hào xuất phát của Xe tăng trống, vẫn tính mọi phí tiếp theo |
| Israel | Xác định mục tiêu cho Tên lửa cảnh giới trên đất bằng thấy ô thứ ba theo hàng và cột ban ngày | Công kích sở chỉ huy dùng Tên lửa bắn tại chỗ với sức mạnh 5 trước che chắn | Phá chốt dùng Pháo kề công sự kiên cố trừ 6 độ bền |

## Nên thử gì trước

1. **Anh và Ấn Độ**. Trong cặp đấu trực tiếp mức Dễ, Anh đạt 38% lượt đầu và 49% khi đổi bộ bản đồ. Kiểm tra thời điểm dùng Quan sát bờ thay vì giữ lệnh cho Hải trình dài. Thử chặn luồng tàu, chiếm ô chéo giữa hoặc buộc Xe tăng Ấn Độ rời hào qua đồi.
2. **Pháp và Trung Quốc**. Xem khác biệt giữa phá địa hình và đánh quân. Đặt cảnh giới trên bến hỗn hợp rồi so với ô khô phía sau bến.
3. **Hàn Quốc và Israel**. Phản pháo chỉ có tác dụng khi mục tiêu hợp lệ đang được che chắn. Dùng Công kích sở chỉ huy khi đồn yếu. Kiểm tra Tư lệnh còn nguyên HP trước lệnh kế tiếp.

## AI trong bản phát hành

[Bảng đối chiếu](RECHECK.md) dùng cùng hạt với bản trước, sau đó thử trên các hạt mới. Ở mức Dễ, Đường sườn núi tăng từ 0 lên 9 lần dùng, Phá chốt từ 0 lên 4 lần trong 2.000 ván khác quốc gia của mỗi nước. Hai lệnh vẫn hiếm. Trên 100 bản đồ mới ở mức Dễ, Ấn Độ dùng Đường sườn núi 14 lần và Israel dùng Phá chốt 2 lần. Ở hai loạt bổ sung Thường và Khó, Israel chưa dùng Phá chốt. Mẫu Khó 200 ván của Israel đạt 55,5% nhưng chưa đủ để kết luận cần chỉnh sức mạnh. Các ghi nhận ở phần tiếp theo dành cho bản trước.

## Gói ngoại tuyến

- Unity 6000.3.30f1 đã dựng WebGL. `python Players/verify_preview.py VN-15B` so khớp 647 tệp trong từng gói với bản đã dựng qua SHA-256.
- Windows x64 giải nén từ ZIP chạy `LacHong.exe --smoke` qua WebView2, phát video, đi quân và nhận phản hồi của AI.
- Android 0.15.2-preview có mã 15002. Chữ ký v3 dùng cùng chứng thư với VN-15-1. Đã kiểm tra bằng apksigner và zipalign. `node Players/touch-test.cjs` kiểm tra hai lệnh hiếm, video, bố cục, thu phóng, kéo và đi quân trên Chrome mô phỏng cảm ứng. Chưa thử thiết bị thật.
- Kiểm tra 22 tệp thoại khác nhau, lấy mẫu 22.050 Hz. Đây là giọng tổng hợp eSpeak NG.

## Kết quả trước cập nhật AI

Trong 26.136 ván chính có một ván hòa ở nhóm cùng quốc gia mức Khó. Thêm 880 ván so sánh bốn cấu hình và 4.000 ván xác nhận, tổng 31.016 ván riêng cho VN-15B. Loạt Dễ dùng 100 bản đồ cho mỗi cặp đổi phe. Thường và Khó có ít bản đồ hơn, chỉ dùng đối chiếu. So với lần đầu chạy, đã sửa phí đồi ở Qua hào và chạy lại mọi cặp có Ấn Độ, ghi đè đúng khóa phiên bản, bản đồ, phe và hạt AI, không cộng trùng.

- Ưu tiên rà cách AI Anh dùng Quan sát bờ trước khi tăng sức mạnh tàu. Dự phòng chiếm hơn 80% lượt dùng ở mức Dễ.
- So sánh lại lợi thế Hoa Kỳ khi trinh sát trong mưa trên nhiều bản đồ Thường và Khó hơn.
- Nhật Bản, Israel và Ấn Độ hiếm khi đủ điều kiện. AI không chọn Đường sườn núi hay Phá chốt trong các trận đối đầu khác nước. Hai ví dụ này có kịch bản từ đội hình gốc để người chơi vẫn thử được. Nên thử nới yêu cầu vị trí hoặc cải thiện cách AI chuẩn bị thế trước khi tăng sát thương.

### Kiểm tra lại 10 cặp

Cả 10 cặp nằm ngoài 45–55% ban đầu đều về trong dải này trên 100 bản đồ mới. Anh gặp Ấn Độ từ 38% lên 49%. Hoa Kỳ gặp Ấn Độ từ 60% xuống 55%. Khi tắt thẻ, đổi phe giữ nguyên hạt AI nên hai quốc gia có thông số như nhau được 50% cho mỗi cặp. Không dùng riêng các cặp được chọn lại để thay thế đánh giá toàn giải. Hiện chưa đủ lý do điều chỉnh sát thương từng nước.

### Bộ thử ban đầu

Từ gốc dự án, chạy `dotnet build Checks -c Release`. Thiết lập `POSITIONS_ONLY=1` và `VN15_PRACTICE=1` cho [kiểm tra mẫu](regression.txt). Gọi `dotnet Checks/bin/Release/net11.0/Tests.dll` với các biến dưới đây trong từng phiên riêng.

| Bộ thử | Biến môi trường |
|---|---|
| Dễ / Thường / Khó | `VN15_SERIES` lần lượt 100, 5, 3 và `VN15_LEVEL` lần lượt 0, 1, 2 |
| Bốn cấu hình | `VN15_AUDIT=10` |
| Xác nhận | `VN15_FIRST_SEED=101`, `VN15_SERIES=100`, `VN15_LEVEL=0`, `VN15_PAIRS=0-8,1-2,1-4,1-9,2-6,3-7,3-9,3-10,4-7,5-7` |

Dùng `node Tools/vn15b-review.cjs` để kiểm tra bảng kết quả, chuyển nhánh và bảo toàn ván đang chơi trên Chrome. Trên máy chủ cục bộ cổng 8765, chạy `node Tools/vn15b.cjs` cho 22 ví dụ, `node Tools/vn15b-orders.cjs` để thử trực tiếp 12 lệnh mới qua HUD, hủy chọn và tua lại, `node Tools/vn15b-touch.cjs` cho màn hình cảm ứng mô phỏng. Xem [độ lớn, thời lượng và SHA-256](voices.json) của các tệp thoại. Chạy `python Tools/report15b.py` để tính lại từ các CSV.

## Tư liệu

Các câu thoại được tổng hợp bằng eSpeak NG theo ngôn ngữ mỗi nước. Video tổng hợp ghi hoạt cảnh từ Chrome WebGL, ghép lại tệp thoại của từng lệnh theo thời điểm bắt đầu phát. Ảnh chụp các lệnh mới bên dưới.

| Quốc gia | I | II |
|---|---|---|
| Anh | [Ảnh](order-3-1.jpg) · [Thoại](../../Web/voices/order-3-1.ogg) | [Ảnh](order-3-2.jpg) · [Thoại](../../Web/voices/order-3-2.ogg) |
| Pháp | [Ảnh](order-5-1.jpg) · [Thoại](../../Web/voices/order-5-1.ogg) | [Ảnh](order-5-2.jpg) · [Thoại](../../Web/voices/order-5-2.ogg) |
| Trung Quốc | [Ảnh](order-6-1.jpg) · [Thoại](../../Web/voices/order-6-1.ogg) | [Ảnh](order-6-2.jpg) · [Thoại](../../Web/voices/order-6-2.ogg) |
| Hàn Quốc | [Ảnh](order-8-1.jpg) · [Thoại](../../Web/voices/order-8-1.ogg) | [Ảnh](order-8-2.jpg) · [Thoại](../../Web/voices/order-8-2.ogg) |
| Ấn Độ | [Ảnh](order-9-1.jpg) · [Thoại](../../Web/voices/order-9-1.ogg) | [Ảnh](order-9-2.jpg) · [Thoại](../../Web/voices/order-9-2.ogg) |
| Israel | [Ảnh](order-10-1.jpg) · [Thoại](../../Web/voices/order-10-1.ogg) | [Ảnh](order-10-2.jpg) · [Thoại](../../Web/voices/order-10-2.ogg) |
