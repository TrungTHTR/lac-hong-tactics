# Lạc Hồng · Bản chơi thử ngoại tuyến

VN-15-4 có mã Android 15004 (0.15.4-preview) và giữ mã gói của VN-15-1. Bản tải gần nhất được ghi ở README gốc. Để đóng gói thử mà không phát hành, chạy `python Players/build.py --version VN-15-4 --local`. Giữ bản lưu bằng chức năng xuất JSON. Chạm một điểm hợp lệ để đi ngay. Tìm video trong **Luật và video** và giọng tổng hợp trong **Phòng trưng bày**. Xem [hướng dẫn kiểm thử VN-13-1](../QA/VN13-1/README.md).

## Tự động lưu và phát hành

Sau khi dựng WebGL và commit mã nguồn trên `codex/unity-tactical-game`, chạy `python Players/build.py --version VN-15B --public-preview` cho bản tiếp theo. Thay VN-15B bằng số phiên bản mới. Mã 15002 dành riêng cho VN-15B, bỏ qua tên VN-15-2. Với bản vá, dùng dạng `VN-13-2`. Từ VN-13-1, versionCode bằng số mốc nhân 1.000 cộng số bản vá. Ví dụ VN-15-1 dùng 15001. Yêu cầu Git LFS và GitHub CLI đã đăng nhập. Lệnh đặt mã Android và nhãn menu trong gói, dựng cả hai nền tảng, kiểm tra CRC, lưu vào Releases, cập nhật bảng README, commit và push lên GitHub. Dùng `--public-preview` cho kho công khai, bỏ tùy chọn này khi kho riêng tư. GitHub Release thử nghiệm chỉ mở sau khi hai tệp khớp SHA-256. Nếu lỗi mạng sau commit, chạy lại với cùng phiên bản và thêm `--resume`.

Nếu bỏ --version, chương trình dùng versionName và đối chiếu versionCode trong manifest và chỉ tự phát hành khi số này mới hơn mọi bản đã lưu. Dùng `--local` hoặc chọn riêng một nền tảng để tránh push. Không sửa tệp trong thư mục Releases đã phát hành.

Chạy `python Players/build.py` từ gốc dự án sau khi có bản Unity WebGL ở Build/. Dùng đối số `android` hoặc `windows` để tạo riêng từng bản. Nếu chưa có Build/, chạy Tools/build.ps1 hoặc dùng đúng phiên bản dữ liệu trong Deploy/runtime sau khi giải nén và sao chép hai thư mục Build, Packs vào Build/. Các tệp giao diện luôn lấy từ Web/.

- Windows x64 cần .NET SDK 11 khi biên dịch và Edge WebView2 Runtime khi chơi. Thư viện NuGet tải về D:\Software\LacHong. Chạy `LacHong.exe --smoke` để thử mở trận AI với hồ sơ riêng.
- Android dùng JDK 21, SDK platform 36, Build Tools 36.0.0 qua JAVA_HOME và ANDROID_HOME. Mã gói vn.lachong.tactics.preview dùng khóa thử riêng trong D:\Software\LacHong\Signing. Không dùng khóa thử hoặc APK này để phát hành trên Play.
- Trình đóng gói cần Python và Pillow. Có thể đổi thư mục công cụ bằng biến LH_TOOLS. Chạy `node Players/touch-test.cjs` trên máy có Playwright và Chrome sau khi build.
- Cả hai bản chạy WebGL từ bộ nhớ thiết bị qua WebView, có kho lưu riêng và không kết nối phòng mạng. Tắt ứng dụng có thể làm gián đoạn hoạt cảnh. Dùng Lịch sử để xuất bản lưu trước khi gỡ app.
- Thử nghiệm trên Android 15 giả lập và Windows x64. Cần thử điện thoại thật để đánh giá độ nóng, RAM, pin, âm thanh và tốc độ tải. Chưa tích hợp Steamworks hoặc Play Games.
