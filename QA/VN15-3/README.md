# VN-15-3 · Duyệt HUD chiến trường

Tải [bản thử VN-15-3](https://github.com/TrungTHTR/lac-hong-tactics/releases/tag/vn15-3-preview-1). Mở [WebGL](http://127.0.0.1:8765/) sau khi chạy StartGame.bat hoặc cài APK hoặc giải nén ZIP và chạy LacHong.exe.

## Thử trong 2 phút

1. Vào **Chơi mới → Chiến thuật nâng cao**. Bật **Học thuyết quốc gia**, chọn Việt Nam rồi bắt đầu trận.
2. Khi chưa chọn quân, xem [toàn bàn](pc-field.jpg). Góc trên trái hiển thị thời tiết hiện tại và biểu tượng nhỏ của vòng sau. Chạm vào cụm để mở [dự báo và địa hình](pc-weather.jpg). Mỗi vòng gồm lượt Đỏ và lượt Xanh.
3. Chọn Bộ binh trên đồng bằng khô. So sánh [Windows ở mức Cao](pc-unit.jpg), [cảm ứng ở mức Vừa](phone-medium.jpg) và [mức Thấp](phone-unit.jpg). Mức Thấp dùng ảnh tĩnh theo loại quân. Mức Vừa và Cao hiển thị model 3D của quốc gia đang chơi. Nút ⓘ mở chỉ số, địa hình, nội tại và thông tin học thuyết.
4. Nhấn giữ **Đào hố cá nhân** để đọc tác dụng, thả tay rồi chạm một lần để [xem lựa chọn](phone-skill.jpg). Chọn **Kích hoạt** để dùng một lệnh. Bỏ chọn quân hoặc đi xong thì thanh kỹ năng sẽ thu lại.
5. Thử [Cổ điển](pc-classic.jpg) để kiểm tra thanh quân khi không có máu và kỹ năng. Trong [thế cờ 33](phone-lesson.jpg), chạm **Mục tiêu** để thu gọn hoặc mở lại gợi ý và nút làm lại.

## Kiểm thử có thể chạy lại

- `node Tools/hud153.cjs` kiểm tra bốn chế độ ở giao diện máy tính và cảm ứng, dự báo, kích hoạt học thuyết Việt Nam và bài tập. Ảnh có tiền tố pc và phone được chụp trên Chrome. Các chiều rộng cảm ứng kiểm tra gồm 640, 800, 844 và 915 px.
- `node Tools/verify-content.cjs --courses-only` giải 17 bài và 33 thế cờ, tải lại tiến độ, nhập và phát lại hai ván mẫu.
- `python Players/build.py --version VN-15-3 --local` tạo gói thử ngoại tuyến. `node Players/touch-test.cjs` dùng các tệp đã đóng gói để kiểm tra cảm ứng trong Chrome.
- Chạy `LacHong.exe --smoke` trong thư mục thử nghiệm riêng để kiểm tra trình phát Windows WebView2 và ghi ảnh HUD.


## Kết quả bản 0.15.3-preview

- [Windows x64 · WebView2](windows-hud.jpg) đã qua video, vào trận, đi quân, AI phản hồi, chọn Bộ binh và kích hoạt năng lực Việt Nam.
- Android 15 giả lập với bản APK 15003 ở 1600 × 720, mật độ 280 dpi. [Toàn bàn](android-board.png) → [chọn Bộ binh k5](android-unit.png) → [mở Đào hố cá nhân](android-skill.png) → [còn 2 lệnh](android-after.png). Đã thử hủy và mở lại trước khi kích hoạt. Chưa đo FPS, nhiệt độ hay mức tiêu thụ pin trên điện thoại thật.
- Chrome đã qua các bài kiểm tra HUD, cảm ứng ngoại tuyến, 17 bài huấn luyện, 33 thế cờ, phục hồi tiến độ và hai replay.
- APK và ZIP đã kiểm tra CRC và đối chiếu các tệp giao diện cùng WebAssembly với bản dựng. Xem [mã SHA-256](checksums.json).
