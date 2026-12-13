# Lạc Hồng · Bản chơi thử ngoại tuyến

VN-08 dùng cùng mã gói với VN-07, mã phiên bản Android là 8. Giữ bản lưu bằng chức năng xuất JSON. Chạm một điểm hợp lệ để đi ngay. Tìm video trong **Luật và video** và giọng tổng hợp trong **Phòng trưng bày**. Xem [hướng dẫn kiểm thử VN-08](../QA/VN08.md).

Chạy `python Players/build.py` từ gốc dự án sau khi có bản Unity WebGL ở Build/. Dùng đối số `android` hoặc `windows` để tạo riêng từng bản. Nếu chưa có Build/, chạy Tools/build.ps1 hoặc dùng đúng phiên bản dữ liệu trong Deploy/runtime sau khi giải nén và sao chép hai thư mục Build, Packs vào Build/. Các tệp giao diện luôn lấy từ Web/.

- Windows x64 cần .NET SDK 11 khi biên dịch và Edge WebView2 Runtime khi chơi. Thư viện NuGet tải về D:\Software\LacHong. Chạy `LacHong.exe --smoke` để thử mở trận AI với hồ sơ riêng.
- Android dùng JDK 21, SDK platform 36, Build Tools 36.0.0 qua JAVA_HOME và ANDROID_HOME. Mã gói vn.lachong.tactics.preview dùng khóa thử riêng trong D:\Software\LacHong\Signing. Không dùng khóa thử hoặc APK này để phát hành trên Play.
- Trình đóng gói cần Python và Pillow. Có thể đổi thư mục công cụ bằng biến LH_TOOLS. Chạy `node Players/touch-test.cjs` trên máy có Playwright và Chrome sau khi build.
- Cả hai bản chạy WebGL từ bộ nhớ thiết bị qua WebView, có kho lưu riêng và không kết nối phòng mạng. Tắt ứng dụng có thể làm gián đoạn hoạt cảnh. Dùng Lịch sử để xuất bản lưu trước khi gỡ app.
- Thử nghiệm trên Android 15 giả lập và Windows x64. Cần thử điện thoại thật để đánh giá độ nóng, RAM, pin, âm thanh và tốc độ tải. Chưa tích hợp Steamworks hoặc Play Games.
