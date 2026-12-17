# Lạc Hồng · VN-13 · Thung lũng sau mưa

[So sánh hình ảnh trước và sau](studio/index.html) với 26 cặp ảnh Unity chụp cùng thông số camera. Bốn nhân vật có góc chân dung, toàn thân và góc nghiêng. Sáu phương tiện và Sở chỉ huy có góc trước và sau. Sở chỉ huy giữ nguyên hình khối và dùng chung vật liệu mới của Việt Nam.

[Bản so sánh chuyển động](studio/motion.mp4) ghép 11 cặp hoạt cảnh ở tốc độ gốc. Hai bên cùng bắt đầu theo mốc của từng đoạn trong bản ghi nên có thể lệch vài khung hình. Các đoạn trong phòng trưng bày chạy theo camera và tỷ lệ sẵn có của trò chơi.

Mở [Review.html](Review.html) trên máy để xem [video](VN13.mp4), kéo thanh so sánh Vừa và Cao, chọn góc toàn bàn hay bờ sông và xem từng quân. [Bảng 11 mẫu](lineup.png) được dựng bằng Blender Workbench. Các ảnh JPG và video lấy từ Unity WebGL trong Chrome. Phần quay màn hình đã ẩn HUD và tắt âm thanh. Video dùng dấu thời gian khi quay và được xuất ở 30 hình/giây.

## Không kích và đường đạn

[Xem 8 cảnh chiến đấu trong WebGL](sortie.mp4) · 25 giây · Chrome, 1280 × 720, đồ họa Cao, tắt HUD và âm thanh.

![Không quân thả bom trên xe tăng](sortie.jpg)

Hai cảnh đầu dùng nước đi hợp lệ trong ván Cổ điển hai người. Đỏ đưa máy bay từ e2 đến e6. Xanh chuyển Hải quân từ c9 sang b9, rời vị trí bảo vệ c8. Đỏ bắn tại chỗ vào c8, hạ Bộ binh và trở lại e6. Sau khi Xanh đi k8 đến k7, Đỏ bay từ e6 về phía e9, bị chặn ở e8. Quân Phòng không tại e9 vẫn còn. Sáu cảnh tiếp theo dùng phòng trưng bày để xem bom, đạn xe tăng, pháo, tên lửa, đạn bộ binh và sóng Phòng không.

Kiểm thử trên Chrome và Edge đã qua các phần lưu và tải lại ván, cảnh giới, thời tiết, đường bay, xem lại và AI. Bộ kiểm thử C# kiểm tra thêm trường hợp trận địa ẩn, HP mục tiêu, ô trở về và số lệnh đã dùng. Số đo hiệu năng ở dưới lấy từ đợt duyệt mẫu trước khi thêm các hiệu ứng này.

## Chơi thử

Chạy [StartGame.bat](../../StartGame.bat) khi đã có bản dựng WebGL trong thư mục Build. Chọn Việt Nam, đặt đồ họa Vừa hoặc Cao. Vào Phòng trưng bày để xem hoạt cảnh riêng. Để xem đồi, núi, hố, rặng tre và thời tiết, tạo trận Chiến thuật nâng cao. Bật hiệu ứng và mặt nước trong cài đặt. Mức Thấp dùng lại các mẫu cũ. Có thể đổi mức giữa trận khi quân dừng di chuyển.

## Phạm vi

- Bộ Việt Nam có 4 nhân vật dùng khung xương, 6 phương tiện và Sở chỉ huy. Các mẫu VN-13 được tạo từ bản gốc tại ArtSource/vietnam và lưu riêng trong [ArtSource/Highlands](../../ArtSource/Highlands). Giữ tên hoạt cảnh và điểm gắn hiệu ứng của bộ cũ. Mẫu Dân quân nữ mặc áo chàm, đội nón lá, buộc tóc sau gáy và quàng khăn đỏ.
- Lần chỉnh tiếp theo của VN-13 thay đổi mặt cắt vùng má, hốc mắt, đường hàm và cách lên màu da. Tóc tạo bằng lọn hình học. Cổ áo, nẹp cúc và tay áo được tạo hình theo thân. Chuyển động vải dựa vào trọng số xương. Chỉnh nhịp quay đầu, thở, chuyển trọng tâm khi bước và phản ứng của hàm trên các clip cũ.
- Các xe dùng cuộn vải có mép gấp, đai và túi bên. Máy bay và tàu được bổ sung chi tiết bề mặt và kính. Shader riêng cho bộ Việt Nam giảm độ bóng trên mặt và vải, điều chỉnh độ sẫm ở hốc và độ phản sáng trên bề mặt kim loại.
- Blender tạo hình, vật liệu, dữ liệu chuyển động, màu và trọng số gió cho 10 nhóm địa hình ở hai mức. Unity ghép địa hình, điều khiển nước, gió, độ ướt, bụi bước chân, vệt nước và chuyển hướng. Các hiệu ứng trên bản đồ và vòng nhận diện phe dùng chung ở mức Vừa và Cao. Mười bộ quân còn lại giữ nguyên.
- LOD0 dành cho trưng bày, hành động, vùng đang xem gần hoặc quân được chọn khi phóng to. LOD1 dùng ở cự ly trung gian. LOD2 dùng ở góc toàn bàn và phía xa. Bộ cũ và mới cùng nằm trong gói Việt Nam để đổi chất lượng ngay trong trận. Chọn mức Thấp chưa tiết kiệm dung lượng tải gói này.
- Đây là bản thử cục bộ. Khuôn mặt, tóc, vải và hình khối phương tiện còn cách điệu. Chưa phát hành APK, Windows hay cập nhật kho tải game.

## Kiểm tra

[geometry.json](geometry.json) ghi số tam giác của từng cấp độ, thông tin hoạt cảnh và cảnh báo. [unity.csv](unity.csv) đối chiếu với tên hoạt cảnh và điểm gắn hiệu ứng cũ. Unity nhận 39 hoạt cảnh trên 11 mẫu, mỗi mẫu có ba cấp độ. Mức chi tiết nhất tối đa 29.260 tam giác, mức xa nhất tối đa 2.780. Kiểm tra tiếp đất trên 1.848 khung hình nhân vật, tiếp xúc tay trong 7 hoạt cảnh mỗi nhân vật và 6 vòng chuyển động phương tiện sau xuất FBX.

Blender còn cảnh báo UV chồng khi dùng chung vùng màu, đỉnh trùng và mặt ẩn trong các lớp hình học, đa giác nhiều cạnh, chi tiết nằm trong thân máy bay và độ cao gốc của một số phương tiện. Unity căn mẫu theo biên lưới. Cần xử lý UV riêng nếu chuyển sang nướng ánh sáng hoặc bản đồ pháp tuyến riêng cho từng mẫu.

Bản chỉnh sửa đã qua kiểm tra trên Chrome về cảnh giới, lưu và tải ván phiên bản 5, thời tiết, máy bay, xem lại và AI. Đã kiểm tra 26 cặp ảnh, phím điều hướng và hai video dài 30,87 và 63,83 giây. Ở lần thử VN-13 trước khi chỉnh lại hình khối, cả [6 tình huống cõng, tách quân](transport-board.json) đã qua kiểm tra vị trí sau khi tải lại và tua replay. Xem ảnh [xe tăng](board-tank-near.jpg), [máy bay](board-air-near.jpg) và [tàu](board-deck-near.jpg). Trang review đã qua kiểm tra phát video, nhảy đoạn, 11 quân, hai góc máy, hai độ phân giải và các liên kết.

## Đo hiệu năng

Chrome WebGL 2 trên GeForce GTX 1060. Cùng trận hai người, mã 22191, camera cố định, có sương, không có lệnh đang chạy. Từng cảnh được làm nóng rồi đo khoảng 6 giây. Vừa dùng độ phân giải kết xuất 85%, Cao dùng 100%. Đếm các khung trình duyệt có gọi lệnh vẽ WebGL trên canvas game. Con số này có thể vượt mức FPS chọn trong menu trên màn hình tần số cao. P95 đo khoảng thời gian giữa các khung đã vẽ. Các số đo ngắn này không đánh giá tải kéo dài, AI đang tính, giao tranh, máy Android hay bản Windows gốc.

| Kích thước | Camera | Vừa FPS | Cao FPS | Vừa P95 | Cao P95 |
|---|---|---:|---:|---:|---:|
| 1280 × 720 | Toàn bàn | 138,2 | 138,2 / 132,7 | 7,1 ms | 7,1 / 13,9 ms |
| 1280 × 720 | Bờ sông | 73,8 | 67,9 / 60,6 | 20,8 ms | 20,9 / 20,9 ms |
| 1920 × 1080 | Toàn bàn | 142,2 | 143,2 | 7 ms | 7 ms |
| 1920 × 1080 | Bờ sông | 90,9 | 68,5 | 14 ms | 20,9 ms |

Hai giá trị trong cùng ô là hai lượt đo riêng. Ở 720p mức Cao, cảnh bờ sông trước khi điều chỉnh LOD đạt 37,2 và 27,8 FPS. Mẫu tối ưu giữ chi tiết quanh tâm camera và quân được chọn. Mức Cao ở 1080p đã vượt trung bình 60 FPS trong hai cảnh trên, nhưng P95 ở bờ sông cao hơn 16,7 ms nên vẫn có khung chậm.

- [Trước khi tối ưu vùng chi tiết](before-lod.json)
- [1280 × 720, có đổi về Thấp rồi trở lại Cao](benchmark.json)
- [1920 × 1080](hd.json)

## Tái kiểm tra tại thư mục gốc

Dùng Blender 5.3, Unity 6000.3.30f1 với Web Build Support, Python, Node, Playwright và Chrome. Công cụ kiểm tra lưới cần qa_check trong bộ blender-asset-qa. Tạo phim cần imageio_ffmpeg trong D:/Software/LacHong/media.

```powershell
$blender = "D:/Software/Blender/blender.exe"
foreach ($tool in "highlands","karst","check_highlands","plate13") {
    & $blender -b --factory-startup --python-exit-code 1 -P "Tools/$tool.py"
    if ($LASTEXITCODE) { throw $tool }
}
foreach ($tool in "check_motion","check_gestures","check_fleet") {
    & $blender -b --factory-startup --python-exit-code 1 -P "Tools/$tool.py" -- vn13
    if ($LASTEXITCODE) { throw $tool }
}
./Tools/build.ps1
python Tools/vn13_report.py
python Tools/serve.py
```

Chỉ chạy kiểm tra trình duyệt sau khi Unity kết thúc và từng tệp đã được ghi xong. Tại cửa sổ PowerShell khác, lần lượt chạy các lệnh sau. Riêng bước tạo lại phim đối chiếu cần bản ghi VN-13 cũ trên máy phát triển ở QA/tmp/vn13/prev.mp4. Nếu lưu bản gốc ở nơi khác, truyền đường dẫn đó cho vn13_compare.py. Phim đã xuất trong thư mục studio mở trực tiếp được.

```powershell
$env:SEED = '22191'
node Tools/vn13.cjs benchmark
node Tools/vn13.cjs hd
node Tools/vn13.cjs review
node Tools/vn13_close.cjs after
$env:SEED = '3219'
node Tools/vn13.cjs film
python Tools/vn13_film.py
node Tools/vn13.cjs sortie
python Tools/vn13_film.py --sortie
python Tools/vn13_compare.py QA/tmp/vn13/prev.mp4
node Tools/vn13_studio_test.cjs
node Tools/vn13_page.cjs
node Tools/vn12.cjs chrome
node Tools/transport.cjs --vn13
```
