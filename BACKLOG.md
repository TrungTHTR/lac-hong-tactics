# Lạc Hồng · VN-08 Preview

Ghi ngày 14/12/2026 · Mã game `214ffa0` · Nhánh `codex/unity-tactical-game`

**Đã triển khai 11/11 mục VN-08 đã duyệt.** Đối chiếu [hướng dẫn duyệt](QA/VN08.md) và [thiết kế](GDD.md). Bỏ đoạn bị ngắt ở mục 1 theo xác nhận của chủ dự án. Mốc trước khi triển khai là VN-07.

1. [x] **Hoạt cảnh di chuyển và cõng quân.** Thêm hoạt cảnh Công binh cõng quân, Tư lệnh vào Sở chỉ huy và quân qua sông.
2. [x] **Giảm hộp thoại.** Bỏ xác nhận khi di chuyển thông thường. Chỉ mở hộp thoại khi cần cõng quân hoặc chọn quân nào sẽ di chuyển trong nhóm đang cõng.
3. [x] **Luật và video hướng dẫn.** Đưa luật và video vào menu. Dùng ảnh chụp và video ghi trực tiếp từ gameplay.
4. [x] **Chế độ tối giản.** Bổ sung chế độ có cách sắp xếp quân cơ giới khác. Đội hình đối xứng 13 quân, hai Xe tăng ở e4 và i4.
5. [x] **Vùng cấm bay.** Thêm vùng tròn của quân Tên lửa. Máy bay đi vào vùng này bị bắn hạ và có hoạt cảnh rơi. Bổ sung quy tắc và hình ảnh mô hình liên quan vào sổ tay. Bán kính hai ô, tính cả tâm và biên. Xét mọi điểm sau khi xuất phát, kể cả hành trình đi xuyên vùng.
6. [x] **Lỗi tầm bay.** Sửa trường hợp máy bay đã bay sang địa phận đối phương rồi không thể di chuyển xa hơn. Kiểm tra riêng với trường hợp vùng cấm bay ở mục 5.
7. [x] **Cài đặt ngoài menu chính.** Sửa lỗi không thể tùy chỉnh đồ họa và bật/tắt âm thanh từ menu chính.
8. [x] **Nhạc nền.** Chuyển sang nhạc hào hùng. Dùng bảy đoạn không lời do dự án tự tổng hợp.
9. [x] **Thoại khi chọn quân.** Mỗi loại quân có khoảng ba câu ngắn, nói bằng ngôn ngữ của quốc gia tương ứng.
10. [x] **Chiếu và Anh hùng.** Hiện hiệu ứng báo chiếu cho cả hai phe và dấu hiệu Anh hùng trên quân đang chiếu Tư lệnh đối phương.
11. [x] **Mô hình Anh hùng.** Thêm phiên bản mô hình nâng cấp khi quân được phong Anh hùng. Giữ danh hiệu đến hết ván, chỉ thay đổi ngoại hình. Chiến thuật phong khi gây sát thương lên Tư lệnh.

Mốc đối chiếu là hai gói VN-07 trên GitHub riêng tư. Luật cũ được giữ khi khôi phục bản ghi phiên bản 1.
