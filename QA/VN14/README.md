# VN-14 · Kiểm tra WebGL

[Xem đoạn chơi thử 20 giây](preview.mp4) · [Kết quả 40 bài](interaction.json) · [Kế hoạch năng lực từng quốc gia](../../TACTICS-ROADMAP.md)

Bản thử cục bộ dùng Unity 6000.3.30f1, URP và WebGL. Video lấy khung hình từ Chrome, ghép theo thời điểm thật, ẩn bảng điều khiển và tắt âm thanh khi quay. Đoạn cuối có chớp sáng. Có thể tắt **Hiệu ứng** trong Cài đặt khi chơi.

| Cảnh | Mốc trong video |
|---|---|
| [Xe tăng và vụ nổ ở mức Cao](blast.jpg) | 0–3,4 giây |
| [Mưa ở mức Vừa](rain.jpg) | 3,4–6,3 giây |
| [Sương đêm](mist.jpg) | 6,3–9,2 giây |
| [Bão](storm.jpg) và [ánh chớp](lightning.jpg) | 9,2–19,9 giây |

![Vụ nổ từ hoạt cảnh xe tăng](blast.jpg)

## Học viện

[Sổ tay trên máy tính](guide.jpg) · [Bố cục ngang 800 × 360](touch-guide.jpg) · [Bài Công binh](engineer.jpg)

- Hoàn thành 16 bài huấn luyện và 24 thế cờ bằng các lệnh hợp lệ do Unity cung cấp. Trong 12 thế nâng cao, gợi ý tìm được 6 chuỗi hai lệnh và 6 chuỗi ba lệnh.
- Kiểm tra tiến độ sau khi tải lại, thử hết lượt chưa thắng, làm lại, thắng bằng thứ tự khác, phát lại hai ván và mở hoạt cảnh của 121 mẫu. Kiểm tra tắt hiệu ứng vẫn giữ màn sương che các ô ngoài tầm quan sát.
- Chrome thông báo ba shader nội bộ Unity không được hỗ trợ trên cấu hình thử gồm CoreCopy, StencilDitherMaskSeed và HDRDebugView. Đã kiểm tra ảnh trực tiếp và không thấy lỗi shader trên lửa, khói, thời tiết, nước hay model. Chưa đo hiệu năng trên điện thoại thật hoặc kiểm tra máy Android với bản này.

## Chạy lại

Dựng bằng `./Tools/build.ps1`, chạy `python Tools/serve.py`, sau đó chạy lần lượt `node Tools/vn14.cjs` và `node Tools/verify-content.cjs`. Để quay lại video, dùng `node Tools/vn14-film.cjs` rồi `python Tools/vn13_film.py --vn14`. Kịch bản quay cần Chrome, Playwright và ffmpeg. Các bản ghi tạm nằm trong `QA/tmp/vn14`.
