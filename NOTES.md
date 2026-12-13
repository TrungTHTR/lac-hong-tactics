# Lạc Hồng · Ghi chú duyệt VN-07

**Ngày 13/12/2026 · VN-07 và phòng LAN**

- Dùng StartVPN.bat để chơi qua Internet trong mạng Tailscale riêng. Chủ máy đăng nhập trên localhost. Bản ZIP đã có chương trình VPN, máy khách cần Tailscale. Không chia sẻ link đăng nhập hoặc thư mục cấu hình thiết bị.
- Chạy StartLAN.bat cho hai người trên mạng riêng, xem [hướng dẫn](README.md#chơi-qua-ip). Người nhận link có thể chiếm ghế Xanh còn trống. Chỉ gửi link cho bạn chơi.
- Khóa ghế nằm trong sessionStorage. Dùng lại cùng tab sau khi tải lại. Đóng tab hoặc tạo phòng khác có thể làm mất quyền trở lại ghế cũ. Máy chủ lưu phòng trong SQLite. Giữ nguyên thư mục RoomsData hoặc volume Docker khi nâng cấp. Thời hạn phòng là 30 phút kể từ lần liên lạc cuối của cả hai bên.
- Bản WebGL LAN cho phép Unity tải AssetBundle qua HTTP từ địa chỉ đang mở game. Build xong sẽ khôi phục thiết lập HTTP của Editor. Không có máy chủ công cộng hoặc dịch vụ chuyển tiếp.
- Bản chụp cũ trong tài liệu mỹ thuật có thể còn ký hiệu viết tắt. Trong bản chơi mới, bấm quân để đọc tên đầy đủ.

### Kiểm tra mỹ thuật

1. Mở [so sánh](QA/World.html) và xem Bộ binh Việt Nam. VN-07 ở trái và VN-06 ở phải trên màn hình rộng. Chọn Tư lệnh, Dân quân và Công binh để so sánh cằm, mắt và nếp da từng vai.
2. Bật **Cả 11 bộ** rồi dùng các phím mũi tên. Nhìn riêng đường bao của xe, cánh và boong khi thu nhỏ. Sở chỉ huy giữ nguyên để làm mốc.
3. Kiểm tra tư thế ngồi và hiệu ứng chuyển động trong [phim](QA/world/film.webm) và trận chơi thử. Ghi ý kiến theo quốc gia, loại quân, góc máy và thời điểm. Ảnh ở cùng góc có thể lệch nhịp chớp mắt hoặc khói.


Trong [bảng so sánh](QA/World.html), chọn hai quốc gia, đổi giữa chân dung và toàn thân rồi dùng phím mũi tên để duyệt 11 loại quân. Đối chiếu cả dáng mũ, ve áo, phù hiệu, đạo cụ và dáng thân xe khi thu nhỏ. Cờ, trang phục và phương tiện là tạo hình hư cấu dành cho trò chơi. Các bộ vẫn có cùng cấu trúc khuôn mặt, họ thân xe và nhịp chuyển động VN-06.

| Quốc gia | Bộ phối | Cận cảnh | Toàn bàn | Góc nhìn và lưới |
|---|---|---|---|---|
| Việt Nam | Đông Sơn | [LOD0](QA/world/vietnam-0.jpg) | [LOD2](QA/world/vietnam-2.jpg) | [Góc nhìn](QA/world/vietnam-views.jpg) |
| Hoa Kỳ | Mesa | [LOD0](QA/world/usa-0.jpg) | [LOD2](QA/world/usa-2.jpg) | [Góc nhìn](QA/world/usa-views.jpg) |
| Liên Xô | Taiga | [LOD0](QA/world/soviet_union-0.jpg) | [LOD2](QA/world/soviet_union-2.jpg) | [Góc nhìn](QA/world/soviet_union-views.jpg) |
| Anh | Heather | [LOD0](QA/world/united_kingdom-0.jpg) | [LOD2](QA/world/united_kingdom-2.jpg) | [Góc nhìn](QA/world/united_kingdom-views.jpg) |
| Đức | Basalt | [LOD0](QA/world/germany-0.jpg) | [LOD2](QA/world/germany-2.jpg) | [Góc nhìn](QA/world/germany-views.jpg) |
| Pháp | Mistral | [LOD0](QA/world/france-0.jpg) | [LOD2](QA/world/france-2.jpg) | [Góc nhìn](QA/world/france-views.jpg) |
| Trung Quốc | Jade | [LOD0](QA/world/china-0.jpg) | [LOD2](QA/world/china-2.jpg) | [Góc nhìn](QA/world/china-views.jpg) |
| Nhật Bản | Kiri | [LOD0](QA/world/japan-0.jpg) | [LOD2](QA/world/japan-2.jpg) | [Góc nhìn](QA/world/japan-views.jpg) |
| Hàn Quốc | Han | [LOD0](QA/world/south_korea-0.jpg) | [LOD2](QA/world/south_korea-2.jpg) | [Góc nhìn](QA/world/south_korea-views.jpg) |
| Ấn Độ | Monsoon | [LOD0](QA/world/india-0.jpg) | [LOD2](QA/world/india-2.jpg) | [Góc nhìn](QA/world/india-views.jpg) |
| Israel | Negev | [LOD0](QA/world/israel-0.jpg) | [LOD2](QA/world/israel-2.jpg) | [Góc nhìn](QA/world/israel-views.jpg) |

## Tư liệu duyệt VN-06

Xem [chuyển động cõng quân](QA/transport.webm) ở tốc độ thường rồi thử 0,5× trong [trang đối chiếu](QA/Review.html). Quan sát khi chân chạm bậc xe, khi hông hạ xuống ghế và khi hai mô hình cùng lên sàn. Kiểm tra từ góc nghiêng và từ trên cao xem có thể phân biệt quân đã lên xe với quân ở ô kế bên không.

Tỉ lệ hành khách và sàn được phóng hoặc thu theo kích thước quân cờ để đọc rõ. Các vị trí chỗ ngồi được định sẵn. Điểm tiếp xúc giữa giày và bậc chỉ xấp xỉ, chưa mô phỏng tiếp xúc vật lý. Hai cách xếp quân trên tàu tuân theo giới hạn hai vị trí của luật hiện hành.

## Xem trong ba phút

Mở [trang đối chiếu VN-05 và VN-06](QA/Review.html) từ thư mục đã giải nén. Xem [14 hoạt cảnh có âm thanh](QA/actions.webm) trước. Khoảng 32 giây đầu là bốn cặp cảnh của Bộ binh, Tư lệnh, Dân quân và Công binh. Tiếp theo là sáu phương tiện. Dùng tốc độ 0,5× trên trang đối chiếu để xem rõ lúc chuyển động tác. Video [chuyển động](QA/motion.webm) chỉ thu hình. Video [hoạt cảnh](QA/review.webm) có âm thanh.

1. So sánh [tạo hình gần](QA/vietnam-0.png) với [mẫu đơn giản dùng ở khoảng cách xa](QA/vietnam-2.png). Hai bảng này do Blender dựng. [Bàn cờ 38 quân](QA/vn/Board.jpg) là ảnh từ Chrome.
2. Trong phòng trưng bày chọn Việt Nam. Thử **Chân dung**, **Biểu cảm**, **Bàn tay**, **Nhận lệnh**, **Đi bộ** và **Đứng nghỉ** với nhân vật. Để ý ánh mắt, nếp gấp quần áo và chuyển động bàn chân ở góc nghiêng. Với xe, chọn **Cận cảnh** rồi kéo ngang để kiểm tra độ xước, màu sơn và phản sáng.
3. Đổi giữa **Đánh quân người** và **Đánh phương tiện**. Bấm **Xem hoạt cảnh** rồi nhấn Space để bỏ qua. Thử một quân người và một phương tiện. Trong trận thật camera chỉ tự cắt cận khi có quân bị loại và đã bật camera điện ảnh.
4. Đổi sang cùng loại quân của một quốc gia khác để so sánh tỷ lệ. Nhìn lại ở góc toàn bàn trước khi duyệt.

## Các góc cần duyệt ở VN-06

| Mẫu | Chân dung | Bàn tay | Nhận lệnh |
|---|---|---|---|
| Tư lệnh | [Biểu cảm](QA/vn/Commander-expression.jpg) | [Găng tay](QA/vn/Commander-hand.jpg) | [Mở tay](QA/vn/Commander-signal.jpg) |
| Bộ binh | [Biểu cảm](QA/vn/Infantry-expression.jpg) | [Găng tay](QA/vn/Infantry-hand.jpg) | [Khép ngón](QA/vn/Infantry-signal.jpg) |
| Dân quân | [Biểu cảm](QA/vn/Militia-expression.jpg) | [Găng tay](QA/vn/Militia-hand.jpg) | [Gật đầu](QA/vn/Militia-signal.jpg) |
| Công binh | [Kính nâng lên](QA/vn/Engineer-expression.jpg) | [Găng tay](QA/vn/Engineer-hand.jpg) | [Phản ứng](QA/vn/Engineer-signal.jpg) |

Ở [cảnh gặp quân người](QA/vn/Infantry-burst.jpg), xem hai cổ tay và vai có chuyển cùng thân không. Ở [cảnh gặp xe](QA/vn/Infantry-lob.jpg), xem tay rời đạo cụ và trở lại có bị giật không. Bốn nhân vật dùng chung kiểu đạo cụ hư cấu. Tên mẫu ngoài đời chỉ là gợi ý mỹ thuật. Hoạt cảnh nhận lệnh dùng cho trưng bày. Luật, sức mạnh quân và cách chuyển camera trong trận được giữ nguyên.

## Phương tiện ở VN-06

[Xem video sáu phương tiện](QA/fleet.webm). VN-06 bổ sung cuộn vải buộc dây ở thân xe, khung vòm kính, vạch sơn trên cánh, phao tròn và viền cửa sổ tàu. Kiểm tra xem hiệu ứng có che mục tiêu khi ăn quân không. Ở góc cận, quan sát độ đều của vòng quay, nhịp nâng hạ, khói có xuất hiện đúng vị trí khi xoay mẫu và độ rõ của hai vệt khí. Với Không quân, bấm **Bay một vòng**. Kéo chuột hoặc đổi góc để ngắt vòng lượn. Trong trận, máy bay di chuyển theo nước đi. Khói giảm ở góc toàn bàn để giữ rõ quân cờ.

## Ảnh WebGL theo quân

| Vai trò | Toàn mẫu | Cận cảnh | Điểm cần xem |
|---|---|---|---|
| Tư lệnh | [Xem](QA/vn/Commander.jpg) | [Gần](QA/vn/Commander-detail.jpg) | Dáng đứng, vành mũ, khuôn mặt và huân chương |
| Bộ binh | [Xem](QA/vn/Infantry.jpg) | [Gần](QA/vn/Infantry-detail.jpg) | Tỷ lệ vai, túi áo, khớp và màu vải |
| Dân quân | [Xem](QA/vn/Militia.jpg) | [Gần](QA/vn/Militia-detail.jpg) | Vành mũ, khăn và khả năng phân biệt với Bộ binh |
| Công binh | [Xem](QA/vn/Engineer.jpg) | [Gần](QA/vn/Engineer-detail.jpg) | Kính, mũ cam và vai áo |
| Xe tăng | [Xem](QA/vn/Tank.jpg) | [Gần](QA/vn/Tank-detail.jpg) | Tỷ lệ thân, đường viền và ngôi sao |
| Pháo binh | [Xem](QA/vn/Artillery.jpg) | [Gần](QA/vn/Artillery-detail.jpg) | Dáng chéo và độ tương phản |
| Phòng không | [Xem](QA/vn/Guard.jpg) | [Gần](QA/vn/Guard-detail.jpg) | Lưới sáng khi nhìn nghiêng |
| Tên lửa | [Xem](QA/vn/Missile.jpg) | [Gần](QA/vn/Missile-detail.jpg) | Cặp khối màu cam khi nhìn từ trên |
| Không quân | [Xem](QA/vn/Plane.jpg) | [Gần](QA/vn/Plane-detail.jpg) | Biên cánh, kính, bóng và màu đỏ |
| Hải quân | [Xem](QA/vn/Navy.jpg) | [Gần](QA/vn/Navy-detail.jpg) | Độ rõ thân tàu trên mặt nước |
| Sở chỉ huy | [Xem](QA/vn/Base.jpg) | [Gần](QA/vn/Base-detail.jpg) | Cờ, các tầng và tỷ lệ với quân khác |

## Phiếu phản hồi

- **Mẫu và góc nhìn** — ghi tên quân, góc gần hoặc toàn bàn và trình duyệt.
- **Giữ lại** — chi tiết, tỷ lệ hoặc phối màu phù hợp.
- **Chỉnh tiếp** — chi tiết muốn thay và ảnh minh họa nếu có.
- **Quyết định** — duyệt, sửa rồi xem lại, hoặc chỉ duyệt một số mẫu. Khi góp ý hãy ghi quốc gia, quân, góc nhìn và mốc giây nếu có.

## Giới hạn và lưu ý sản xuất

- Mẫu thiết kế riêng theo hướng bán hiện thực cách điệu. Mặt được dựng theo đường cắt đầu, có độ nổi của mũi, gò má, hốc mắt và hàm. Cử động mặt gồm chớp mi, đảo mắt, chuyển chân mày, gò má, hàm và hai khóe môi. Bốn mẫu có chung cấu trúc khuôn mặt. Cử động miệng chỉ gợi lời đáp, chưa đồng bộ lời thoại. Vải có nếp dựng sẵn và biến dạng theo xương, chưa mô phỏng vật lý. Bốn xe mặt đất dùng chung họ thân xe. Nhân vật dùng chung khung chuyển động, có chỉnh vị trí vai và khuỷu cho tỷ lệ mới.
- Các ô màu, vải và vân vật liệu dùng chung trong DongSon.png. Mặt nạ Weathering.png tạo dấu mòn theo lớp UV thứ hai, không có bản đồ vết xước được vẽ tay cho từng xe. UV chồng có chủ đích để giữ một vật liệu mỗi mẫu. Không dùng trực tiếp bộ UV này để bake riêng toàn thân. Cần mở UV mới nếu muốn thêm vết xước theo từng mảng hoặc tạo bản đồ chi tiết riêng cho từng quân.
- Kết quả [kiểm tra Blender](QA/vietnam-models.json) dành cho LOD0 ở tư thế nghỉ. Vẫn có cảnh báo UV chồng, mặt đa giác, mặt khuất và độ cao gốc của một số mẫu. Unity căn lại theo biên lưới. Kiểm tra từng khung khi chạy và ngã vẫn cần người xem.
- Chỉnh riêng các bộ mới trong Tools/world_style.py. Giữ ArtSource/vietnam làm mẫu tham chiếu. Sao lưu mọi sửa tay trước khi chạy script. Đừng ghi đè kho Flutter hay các bộ khác. Giữ tương thích tên quân, tên LOD, xương và clip khi đổi FBX.
- Lưu tiến độ tại trình duyệt theo địa chỉ truy cập. Xuất JSON trước khi đổi trình duyệt hoặc xóa dữ liệu. Khi đang chạy bản cũ ở cổng 8765, dừng máy chủ cũ trước khi chạy bản mới. Không cần tài khoản game.
- Tên hiển thị là Lạc Hồng, tên kỹ thuật Unity là Lac Hong, tên kho là lac-hong-tactics. Đường dẫn làm việc cũ được giữ để tránh thay đổi các lối tắt và máy chủ đang dùng.
