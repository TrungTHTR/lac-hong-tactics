# Lạc Hồng trên Oracle Cloud Singapore

Máy đích là một VPS Ubuntu ARM64 chuyên chạy game. Máy chủ phòng và WebGL nằm trong cùng image. Tailscale Serve trên VPS nhận HTTPS trong mạng riêng rồi chuyển đến Kestrel tại `127.0.0.1:8766`. Người chơi dùng trình duyệt trên thiết bị có quyền truy cập VPN. Không cần mở cổng game cho Internet.

GitHub Actions tạo và kiểm thử image trên runner ARM64. Workflow chỉ kết nối với một máy đã có sẵn khi bật deploy. Nó không tạo tài nguyên Oracle, thay đổi quy tắc mạng của Oracle hoặc đăng nhập tài khoản thay bạn.

## 1. Chuẩn bị máy đích một lần

1. Trong OCI, chọn Singapore `ap-singapore-1` hoặc Singapore West `ap-singapore-2`. Chọn instance Ampere A1 với Ubuntu 24.04 ARM64 và ổ đĩa lưu được qua lần khởi động lại. Kiểm tra nhãn Always Free và ước tính chi phí trước khi tạo. Xem [khu vực OCI](https://docs.oracle.com/en-us/iaas/Content/General/Concepts/regions.htm) và [giới hạn Always Free](https://docs.oracle.com/en-us/iaas/Content/FreeTier/freetier_topic-Always_Free_Resources.htm).
2. Dùng console hoặc đường quản trị riêng để chuẩn bị VPS. Cài [Docker Engine và Compose plugin](https://docs.docker.com/engine/install/ubuntu/) và [Tailscale cho Linux](https://tailscale.com/download/linux). Dùng OpenSSH trên VPN cho triển khai. Không mở SSH cho mọi IP.
3. Bật [MagicDNS](https://tailscale.com/docs/features/magicdns) và [HTTPS](https://tailscale.com/docs/features/https-certificates) trong tailnet. Chọn tên máy không chứa thông tin riêng tư vì tên trên chứng chỉ có thể xuất hiện trong nhật ký chứng chỉ công khai.
4. Trên VPS mới, kết nối Tailscale rồi đặt [Tailscale Serve](https://tailscale.com/docs/reference/tailscale-cli/serve) ở chế độ nền. Không bật Funnel. Kiểm tra cấu hình hiện có trước khi dùng nếu VPS đang phục vụ ứng dụng khác.

```bash
uname -m
docker compose version
sudo tailscale up --hostname=lac-hong
sudo tailscale serve --bg http://127.0.0.1:8766
tailscale serve status
```

Cần thấy `aarch64`, Docker Compose v2 trở lên và địa chỉ dạng `https://lac-hong.<tailnet>.ts.net`. Trước khi game chạy, Serve chưa có dịch vụ phía sau để trả lời. Dùng tên đầy đủ do Serve báo, kể cả khi Tailscale đã thêm hậu tố vì trùng tên.

## 2. Quyền triển khai

Dùng tài khoản Linux dành riêng cho deploy có quyền chạy Docker và quyền ghi vào `~/lac-hong`. Quyền điều khiển Docker tương đương quyền quản trị máy. Giới hạn quyền sửa workflow và push vào nhánh triển khai.

- Thêm khóa **công khai** của bộ khóa SSH triển khai vào `~/.ssh/authorized_keys` của tài khoản này. Giữ khóa riêng trong GitHub Actions Secrets.
- Trong chính sách tailnet, cho phép thiết bị gắn `tag:ci` truy cập TCP 22 và 443 trên VPS. Người chơi chỉ cần 443. Kiểm tra để các quy tắc cấp quyền rộng hơn không vô tình cho người chơi truy cập SSH.
- Tạo OAuth client cho [Tailscale GitHub Action](https://github.com/tailscale/github-action) với quyền ghi `auth_keys` và được phép cấp `tag:ci`. Runner tham gia mạng tạm thời khi triển khai.
- Từ phiên quản trị tin cậy trên VPS, lấy khóa host SSH bằng `cat /etc/ssh/ssh_host_ed25519_key.pub`. Thêm tên MagicDNS thật vào đầu dòng để tạo bản ghi known_hosts. Không tắt bước kiểm tra host.

Trong repository, vào **Settings → Secrets and variables → Actions**. Điền các biến và bí mật cấp repository dưới đây. Không lưu giá trị thật trong Git, ảnh chụp hay log.

| Loại | Tên | Giá trị |
|---|---|---|
| Variable | `OCI_MAGICDNS` | Tên đầy đủ dạng `lac-hong.example.ts.net`, không có giao thức, đường dẫn hoặc cổng |
| Variable | `OCI_SSH_USER` | Tên tài khoản triển khai trên VPS |
| Variable | `OCI_AUTO_DEPLOY` | Để trống khi thử. Giá trị `true` bật triển khai khi push thay đổi liên quan |
| Secret | `TS_OAUTH_CLIENT_ID` | ID client Tailscale |
| Secret | `TS_OAUTH_SECRET` | Bí mật của client |
| Secret | `OCI_SSH_PRIVATE_KEY` | Toàn bộ khóa triển khai OpenSSH dành cho CI, không yêu cầu nhập tương tác |
| Secret | `OCI_SSH_KNOWN_HOSTS` | Một dòng `lac-hong.example.ts.net ssh-ed25519 <khóa-host-công-khai>` |

## 3. Chạy và kiểm tra

Mở [Lac Hong - Oracle ARM64](https://github.com/TrungTHTR/lac-hong-tactics/actions/workflows/oci-arm64.yml), chọn **Run workflow**, nhánh `codex/unity-tactical-game`. Lần đầu giữ ô deploy trống. Sau khi cấu hình máy đích, chạy lại và chọn deploy. Cũng có thể dùng GitHub CLI.

```bash
gh workflow run oci-arm64.yml --ref codex/unity-tactical-game -f deploy=false
gh workflow run oci-arm64.yml --ref codex/unity-tactical-game -f deploy=true
```

Chỉ dùng lệnh thứ hai khi muốn thay phiên bản trên VPS. Các push thay đổi `Assets/Domain`, `Rooms`, `Web`, `Deploy` hoặc workflow sẽ chạy kiểm thử. Bước triển khai chỉ chạy trên nhánh đã chỉ định. Image được chuyển trực tiếp qua SSH trên Tailscale và nạp bằng Docker. Không có registry công khai.

Sau deploy, xác minh từ thiết bị khác trong tailnet.

1. Truy cập `https://<tên-MagicDNS>/healthz` và kiểm tra trường `status` bằng `ok`. Mở trang gốc để tải game.
2. Chọn **Chơi qua IP → Tạo phòng**. Link phải bắt đầu bằng HTTPS của VPS. Dùng thiết bị thứ hai ngoài LAN, đã kết nối VPN, để vào phòng và đi thử cả hai bên.
3. Giữ nguyên tab, tải lại trang rồi chọn **Trở lại phòng**. Kiểm tra quân, lượt và nhật ký. Mã phòng chỉ để vào ghế còn trống. Khóa ghế gắn với tab và địa chỉ trình duyệt.
4. Kiểm tra một thiết bị ngoài tailnet không truy cập được. Khi đã hài lòng mới bật tự động triển khai nếu muốn.

## 4. Lưu trữ và vận hành

- Một tiến trình Rooms dùng volume Docker `lac-hong-rooms` tại `/data/rooms.sqlite3`. Không chạy nhiều bản ghi chung tệp. Phòng hết hạn sau 30 phút không hoạt động, tính cả thời gian dừng dịch vụ.
- Trên VPS, xem trạng thái bằng `docker ps` và log bằng `docker logs --tail 50 lac-hong-rooms-1`. Kiểm tra dung lượng với `docker system df`. Giữ image trước đó cho phục hồi.
- Nếu HTTP cục bộ không đạt sau khi thay container, `activate.sh` thử khởi động lại phiên bản đã ghi trong `current` và `current.yaml`. Lỗi HTTPS bên ngoài sau bước này làm workflow báo lỗi. Kiểm tra Serve, DNS và quyền mạng trước khi quyết định quay lại.
- Để quay lại một image tương thích còn trên máy, chạy `cd ~/lac-hong` rồi `bash activate.sh <SHA-40-ký-tự> <tên-MagicDNS>`. Thay đổi luật có thể ảnh hưởng việc dựng lại ván cũ. Nên hoàn tất các ván đang chơi trước khi đổi luật.
- Khi sao lưu, dừng container trong thời gian bảo trì, sao chép toàn bộ thư mục dữ liệu gồm tệp WAL nếu có, rồi khởi động lại. Không xóa volume và không đóng gói cơ sở dữ liệu vào bản WebGL. Khôi phục vào volume riêng và kiểm tra trước khi thay dữ liệu thật.

## 5. Cập nhật tài nguyên Unity

Trình duyệt dùng HTML, JS, CSS và âm thanh từ `Web/` theo commit hiện tại. Unity player và 11 AssetBundle đến từ [bản đóng gói riêng tư](https://github.com/TrungTHTR/lac-hong-tactics/releases/tag/webgl-vn11-1). Sửa C# phía Unity, luật dùng chung, shader hoặc tài nguyên cần build lại WebGL để tránh lệch giữa người chơi và máy chủ.

1. Chạy `./Tools/build.ps1` trên máy có Unity và kiểm tra game.
2. Từ thư mục gốc, chạy `python Deploy/runtime.py pack`, sau đó `python Deploy/runtime.py unpack`. Mã kiểm tra nằm tại `Deploy/unity-webgl.sha256`.
3. Đăng `Deploy/unity-webgl.zip` dưới một tag prerelease mới trong repo riêng tư. Cập nhật tag trong workflow cùng checksum và mã nguồn liên quan trong cùng một lần push. Tránh ghi đè tag của bản đang chạy.

Trên máy Windows phát triển, dùng `D:\Software\LacHong` cho thư viện cài thêm. Máy đích Linux sử dụng Docker và Tailscale của chính VPS.
