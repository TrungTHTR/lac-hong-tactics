# Lạc Hồng · Cờ Tư Lệnh 3D

**VN-07 · Bản duyệt chân dung và phương tiện của 11 quốc gia**　|　[Thiết kế trò chơi](GDD.md)　|　[Phiếu review và lưu ý](NOTES.md)　|　[Kiểm thử](QA/README.md)

Mở [QA/World.html](QA/World.html) trên máy để đối chiếu VN-07 với VN-06 hoặc so sánh hai quốc gia, xem 44 chân dung, 121 ảnh toàn mẫu, bảng lưới và [phim WebGL](QA/world/film.webm). Sau khi chạy **StartGame.bat**, nút **Mở trong game** đưa bạn đến đúng mẫu và tình huống đã chọn. Ví dụ [Bộ binh Hoa Kỳ](http://127.0.0.1:8765/?review=world&nation=1&kind=2) và [Hải quân Trung Quốc](http://127.0.0.1:8765/?review=world&nation=6&kind=10&scene=wingtank).

![Mười một chân dung Bộ binh trong Unity WebGL](QA/world/portraits.jpg)

[Xe tăng](QA/world/fleet-5.jpg) · [Không quân](QA/world/fleet-9.jpg) · [Hải quân](QA/world/fleet-10.jpg)

## Tư liệu Việt Nam ở VN-06

![Tư lệnh, Bộ binh, Dân quân và Công binh trong sáu tư thế](QA/poses.png)

[Video cõng quân](QA/transport.webm) · [14 cảnh ăn quân có âm thanh](QA/actions.webm) · [So sánh hai phiên bản tại máy](QA/Review.html) · [Video chuyển động](QA/motion.webm) · [Ảnh từ WebGL](QA/vn) · [Video phương tiện](QA/fleet.webm) · [Video hoạt cảnh](QA/review.webm) · [Mẫu toàn bàn](QA/vietnam-2.png)

Mở **QA/Review.html** sau khi giải nén để xem ảnh cũ và mới, bốn góc nhân vật, sáu phương tiện, năm video và bảng mẫu. Trong **Phòng trưng bày → Việt Nam**, chọn **Chân dung** để thấy chớp mắt và chuyển hướng nhìn. **Bàn tay** theo cổ tay để xem độ cong của ngón và nếp ở tay áo. **Nhận lệnh** phát cử chỉ giơ tay và gật đầu trong phòng trưng bày. **Biểu cảm** đưa máy quay đến gần khuôn mặt trong lúc thực hiện cử chỉ. **Đi bộ** đưa camera về toàn thân. **Đứng nghỉ** cho xem nhịp thở và chuyển trọng tâm. Kéo chuột để xoay, cuộn để thu phóng và dùng **Cận cảnh** để xem trang phục hoặc bề mặt xe. Khi máy chủ đã chạy, có thể [mở thẳng Bộ binh](http://127.0.0.1:8765/?review=vn&kind=2) hoặc [xem Xe tăng](http://127.0.0.1:8765/?review=vn&kind=5).

Dành cho Chrome và Edge trên máy tính. Chơi tại máy hoặc [tạo phòng riêng qua IP](#chơi-qua-ip). Trong trận, bấm vào quân để xem tên đầy đủ. Quân đang chở hiển thị số hành khách. Chọn nhóm để xem tên từng quân.

VN-06 điều chỉnh dáng cầm hai tay, độ trễ giữa hông và vai, chuyển động khi đổi tư thế và nhịp camera lúc ăn quân. Mở Bộ binh [gặp quân người](http://127.0.0.1:8765/?review=vn&kind=2&scene=person) hoặc [gặp phương tiện](http://127.0.0.1:8765/?review=vn&kind=2&scene=vehicle) rồi bấm **Xem hoạt cảnh**. Chọn **Việt Nam → Không quân → Bay một vòng** để xem máy bay nghiêng cánh và trở về điểm đầu. Các phương tiện còn lại tự chạy hoạt cảnh ngay cả khi chọn **Cận cảnh**.

Khi Unity đang build vào thư mục Build, chờ lệnh hoàn tất trước khi mở hoặc tải lại trang. Unity có thể ghi tệp dữ liệu sớm hơn mã WebAssembly. Tệp từ hai bản khác nhau có thể làm trình duyệt dừng ở màn hình tải.

## Duyệt vận chuyển

Sau khi bật máy chủ, chọn một đường dẫn và bấm **Xem hoạt cảnh**. Xoay bằng cách kéo chuột sau khi quân đã lên đủ. Trong danh sách **Hoạt cảnh** có cả phương án chở lẻ.

| Mẫu Việt Nam | Tình huống |
|---|---|
| Xe tăng | [Bộ binh leo lên ghế bên xe](http://127.0.0.1:8765/?review=vn&kind=5&scene=troop) |
| Máy bay | [Chở xe tăng và Bộ binh](http://127.0.0.1:8765/?review=vn&kind=9&scene=lift) |
| Hải quân | [Chở máy bay và xe tăng](http://127.0.0.1:8765/?review=vn&kind=10&scene=wingtank) · [Chở máy bay và Bộ binh](http://127.0.0.1:8765/?review=vn&kind=10&scene=wingtroop) |

Trong trận có thể thử nhanh bằng **Huấn luyện** bài 6 và 7. Cõng và tách giữ góc toàn bàn. Khi tua replay, mô hình được dựng theo trạng thái sau nước đã chọn.

## Chơi

1. Giải nén đầy đủ file ZIP. StartGame.bat cần Python 3.10 trở lên. StartLAN.bat trong ZIP có sẵn máy chủ cho Windows x64.
2. Chạy **StartGame.bat** và giữ cửa sổ máy chủ trong lúc chơi. Đường dẫn mặc định là http://127.0.0.1:8765/.
3. Chọn **Chơi mới** để đấu AI hoặc chơi hai người. Chọn **Huấn luyện** để học qua tám tình huống. Âm thanh bắt đầu sau lần bấm đầu tiên.
4. Kéo chuột để xoay, giữ chuột phải và kéo để dịch chuyển, dùng con lăn để thu phóng. Chọn quân và điểm được tô sáng, xem lệnh rồi xác nhận. Nhấn Space để bỏ qua hoạt cảnh và Esc để mở menu.
5. Trong trận, bấm Menu để lưu thủ công. Trên menu chính, **Lịch sử và xem lại** cho phép tải, xuất và nhập bản ghi JSON. Không xoá dữ liệu trang nếu chưa xuất các ván cần giữ. Trình duyệt và địa chỉ khác có kho lưu riêng.

## Xem thử hiệu ứng

Chọn **Phòng trưng bày**, chọn quốc gia và quân, rồi bấm **Xem hoạt cảnh**. Với nhân vật và phương tiện của cả 11 quốc gia, chọn **Đánh quân người**, **Đánh phương tiện**, **Đánh máy bay** hoặc **Khi bị hạ**. Đây là các cảnh diễn thử, có thể xem cả những cặp quân mà luật không cho phép gặp nhau trong trận. Sở chỉ huy giữ cảnh mặc định. Mỗi lần xem dùng hai mẫu riêng và không ghi vào ván đang lưu. Nhấn Space để bỏ qua. Cài đặt rung màn hình và âm lượng có hiệu lực trong phần xem thử.

Trong trận, sát thương chưa đủ để loại quân chỉ làm quân rung nhẹ. Khi bị loại, bốn loại quân người chuyển sang hoạt cảnh ngã. Các mẫu còn lại có chớp sáng, khói và mảnh lửa. Tắt lưới và dùng con lăn để nhìn sát mặt nước, bờ đá và tre ven bàn.

Hai bản ghi mẫu nằm trong thư mục samples của ZIP, hoặc QA/samples trong mã nguồn. Mở **Lịch sử và xem lại → Nhập ván đã lưu**, chọn classic.json hoặc tactical.json, sau đó nhấn **Xem lại** ở màn hình kết quả.

## Chơi qua IP

### Qua Internet bằng VPN riêng

1. Giải nén ZIP trên Windows x64. Chạy **StartVPN.bat** rồi mở [đăng nhập trên máy chủ](http://127.0.0.1:8766/vpn). Xác nhận thiết bị **lac-hong** trong mạng Tailscale của bạn. Không gửi đường dẫn đăng nhập cho người khác.
2. Mở [game trên máy chủ](http://127.0.0.1:8766/). Chọn **Chơi qua IP → Tạo phòng**. Gửi link IP VPN kèm mã phòng cho người chơi Xanh.
3. Người chơi Xanh dùng [Tailscale](https://tailscale.com/download/windows) và kết nối vào mạng riêng có quyền truy cập thiết bị lac-hong. Có thể dùng [chia sẻ một thiết bị](https://tailscale.com/docs/features/sharing) nếu người chơi ở mạng Tailscale khác. Mở link mời và bấm **Vào phòng**.
4. Giữ máy chủ hoạt động. Ctrl+C kết thúc phiên. Chế độ này chỉ phục vụ trên máy chủ và VPN. Không cần mở cổng router hoặc chạy StartLAN.bat cùng lúc.

Máy chủ dùng [tsnet](https://tailscale.com/docs/features/tsnet). Thông tin đăng nhập thiết bị nằm ngoài repo tại `%APPDATA%/LacHong/PrivateVPN`. Không chia sẻ thư mục này. Mã phòng dùng để nhận ghế Xanh. Những thiết bị có quyền truy cập máy chủ VPN có thể tải game.

### Chỉ dùng trong LAN tin cậy

1. Máy chủ chạy **StartLAN.bat** rồi mở [Lạc Hồng trên máy chủ](http://127.0.0.1:8766/). Giữ cửa sổ máy chủ trong suốt trận. Nếu dùng mã nguồn, hãy build WebGL trước khi chạy.
2. Chọn **Chơi qua IP**, chọn luật và quốc gia rồi bấm **Tạo phòng**. Chủ phòng chơi Đỏ, đi trước.
3. Bấm **Sao chép** cạnh IP mạng chung và gửi link cho người chơi Xanh. Khách mở link rồi bấm **Vào phòng**. Nếu mở trang chủ ở cùng IP và cổng 8766, khách có thể nhập mã 8 ký tự. Máy khách chỉ cần trình duyệt.
4. Nếu tải lại trang, chọn **Chơi qua IP → Trở lại phòng** trong cùng tab, cùng địa chỉ. Khi hết trận, mỗi người có thể xem lại từ lịch sử của mình. Ctrl+C dừng máy chủ và xóa các phòng đang mở.

Chỉ dùng trong LAN tin cậy hoặc VPN riêng có địa chỉ IPv4 riêng. Hai máy khác mạng cần kết nối cùng VPN trước khi chạy máy chủ. Nếu không vào được, kiểm tra IP dùng chung và quyền TCP 8766 trong mạng riêng của Windows. Máy chủ dùng HTTP và cho phép các máy trên mạng đó tải bản WebGL. Mã phòng giới hạn chỗ chơi. Không chuyển tiếp cổng ra Internet. GitHub chỉ lưu mã nguồn và tài nguyên trong repo riêng tư. Máy chủ Python ở cổng 8765 vẫn dành cho chơi tại máy.

## Luật và mặc định

- Luật cộng đồng tham khảo từ [bài cơ bản](https://www.cotulenh.vn/kien-thuc/luat-choi-co-tu-lenh) và [hướng dẫn](https://www.cotulenh.vn/guide). Chưa áp dụng phong Anh hùng hoặc tính điểm chiếm Sở chỉ huy.
- Cổ điển dùng một lệnh mỗi lượt. Bắt Tư lệnh hoặc chiếu hết để thắng. Khi có nhiều cách bắt, chọn tiến vào hoặc đứng tại chỗ. Chọn nhóm quân, sau đó chọn quân thành viên để tách. Tư lệnh trong nhóm được che mặt.
- Chiến thuật dùng tối đa ba lệnh cho ba quân, có thể kết thúc sau lệnh đầu. Quân chở và thành viên liên quan không thể lặp hành động trong lượt. Không áp dụng chiếu. Mất Tư lệnh là thua.
- Che chắn cố định giảm 1 hoặc 2 máu sát thương, tối thiểu còn 1. Nếu quân đích sống sót, quân đánh giữ nguyên vị trí. Ván hòa nếu cùng trạng thái xuất hiện ba lần hoặc hết nước hợp lệ ngoài thế chiếu. Hai bên dùng cùng chỉ số.
- Một số tình huống không có mô tả chi tiết trong bài cơ bản được quy định trong mã trò chơi, gồm tương tác địa hình hỗn hợp, nhóm quân, vùng cấm, cách tính lặp thế và hòa. Đây là biến thể thử nghiệm độc lập.

## Phát triển từ mã nguồn

Để đóng gói VPN, cài thêm Go 1.27.4 trở lên. Dùng Unity Editor 6000.3.30f1 cùng Web Build Support, URP 17.3, Blender 5.3, .NET SDK 11 và Python 3.12. Repository đã kèm FBX và âm thanh. Không cần chạy lại bước tạo tài nguyên khi chỉ đổi gameplay.

```powershell
dotnet run --project Checks -c Release
./Tools/build.ps1
python Tools/serve.py
```

Khi chỉ thay đổi FBX, dùng `./Tools/packs.ps1` để cập nhật 11 gói mô hình. Chạy `python Tools/audit.py` để kiểm tra danh mục và `node Tools/verify-content.cjs` để phát lại 20 bài và mở lần lượt 121 mẫu bằng trình duyệt.

Chạy `./Tools/package.ps1` để đóng gói. Trong cửa sổ khác, cài Playwright bằng `npm install --no-save playwright`, sau đó chạy `node Tools/smoke.cjs chrome` và `node Tools/smoke.cjs msedge` trên máy đã cài hai trình duyệt. Dùng `node Tools/motion-vn.cjs` để chụp và quay bốn nhân vật. Chạy lại với `node Tools/motion-vn.cjs --film-only` để ghi video riêng, tránh khựng hình khi chụp ảnh. Thêm `--fleet` để ghi riêng phương tiện. Cờ `--stills-only` chỉ chụp ảnh. Dùng `node Tools/review-vn.cjs` để chụp 11 mẫu ở hai góc từ phòng trưng bày và `node Tools/review.cjs` để quay video WebM từ canvas, kiểm tra sự kiện và chụp các cảnh tiêu biểu vào QA. Giao diện HTML nằm trong Web. Scene Delta chạy logic C# và render 3D. Cần build Web để dùng đầy đủ giao diện. Không mở trực tiếp index.html qua file://.

## Dựng lại bộ mở rộng

Chạy tại thư mục gốc với Blender 5.3 trên PATH. Lệnh đầu ghi lại cả 11 bộ từ khung xương Việt Nam hiện có, cần sao lưu các chỉnh sửa tay trước khi tái tạo. Dùng khoảng nửa mở, ví dụ `-- 1 2` cho Hoa Kỳ. Nếu thêm chỉ số quân, lệnh chỉ dựng các loại đã chỉ định và giữ bảng màu sẵn có. Thêm `--paint` khi muốn cập nhật cả màu da, râu và chất liệu. Để giữ đúng tư thế xuất, dùng các nguồn .blend đã lưu trong ArtSource/vietnam.

```powershell
blender -b --factory-startup --python-exit-code 1 -P Tools/world_roster.py -- 0 11
blender -b --factory-startup --python-exit-code 1 -P Tools/check_roster.py
blender -b --factory-startup --python-exit-code 1 -P Tools/check_acting.py -- world
blender -b --factory-startup --python-exit-code 1 -P Tools/check_fleet.py -- world
blender -b --factory-startup --python-exit-code 1 -P Tools/world_sheet.py -- usa
```

Lặp lại lệnh cuối theo tên thư mục quốc gia. Nếu đã cài blender-asset-qa trong `~/.codex/skills`, chạy Blender với `-P Tools/world_qa.py --` để làm mới báo cáo LOD0. Sau khi build Unity, chạy `python Tools/world_audit.py` và `python Tools/audit.py`. Mở máy chủ nội bộ trước khi chạy các lệnh ghi hình Playwright.

```powershell
node Tools/world-review.cjs
node Tools/world-review.cjs --film
node Tools/transport.cjs --world
node Tools/verify-content.cjs
node Tools/check-world.cjs
```

## Tái tạo tài nguyên Việt Nam

Các lệnh sau ghi lại tài nguyên do công cụ tạo. Chạy từ thư mục gốc với Python có numpy và Pillow.

```powershell
python Tools/atlas.py
python Tools/sound.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/roster.py -- 0 1 0 2 3 4 5 6 7 8 9 10
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_acting.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_fleet.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_roster.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/vn_sheet.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/vn_sheet.py -- poses
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_motion.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_gestures.py
& 'D:/Software/Blender/blender.exe' -b --factory-startup --python-exit-code 1 -P Tools/check_cloth.py
```

Hai số đầu 0 và 1 giới hạn ở Việt Nam. Mười chỉ số tiếp theo lọc bốn nhân vật và sáu phương tiện, giữ nguyên Sở chỉ huy. Chỉ số kết thúc không được tính. Lệnh ghi đè các tệp nguồn và FBX tương ứng. Mẫu Việt Nam dùng [vietnam.py](Tools/vietnam.py), các mô-đun vn_detail, vn_fleet, vn_tailor, vn_motion, vn_performance, vn_finish, vn_surface, atlas DongSon, mặt nạ Weathering và ba mức chi tiết. Mười bộ còn lại dùng Livery.png trong từng thư mục quốc gia. Tools/vn07.py và Tools/vn07_fleet.py xử lý chân dung và hình dáng phương tiện. Chỉ thêm --reference vào Tools/roster.py khi cần dựng lại khung VN-06 rồi tạo lại VN-07. Bảng [24 tư thế](QA/poses.png) và báo cáo [tiếp đất](QA/motion.json) được tạo bởi hai lệnh cuối. Giữ cấu trúc thư mục để Blender đọc `Assets/Resources/DongSon.png` theo đường dẫn tương đối. Khi đổi atlas trong Resources cần chạy build đầy đủ. Nếu đã cài skill blender-asset-qa, có thể chạy Blender với `-P Tools/vn_qa.py` để kiểm tra các lưới LOD0 ở tư thế nghỉ. Tranh nền menu được tạo bằng OpenAI ImageGen. Nhạc và tiếng động do Tools/sound.py tổng hợp. Phần mềm chưa được nghiệm thu để phát hành công khai.

