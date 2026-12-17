# VN-13-1 · Duyệt đội hình

[Quay lại trang tải game](../../README.md#phiên-bản-và-tải-bản-chơi-thử) · [Thiết kế](../../GDD.md) · [Bộ Việt Nam VN-13](../VN13/)

## Trong trận

Hai đội Hoa Kỳ và Nhật Bản ở đầu trận và sau hai nước Dân quân từ g5 đến g6, từ g8 đến g7. So sánh với [khung hình khi tua lại](replay.jpg).

![Đầu trận](opening.jpg)

![Dân quân hai phe đối mặt](opponents.jpg)

| Thấp | Vừa | Cao |
|---|---|---|
| [![Thấp](quality-0.jpg)](quality-0.jpg) | [![Vừa](quality-1.jpg)](quality-1.jpg) | [![Cao](quality-2.jpg)](quality-2.jpg) |

## Bộ mẫu Blender

Mở [Review.html](Review.html) trên máy sau khi tải kho mã nguồn. Chọn quốc gia và kéo thanh so sánh. Thư mục `QA/world` chứa ảnh đối chiếu của bộ cũ. Các ảnh mẫu và video bên dưới được dựng từ Blender với ánh sáng phòng mẫu.

[Chuyển động của nhân vật và phương tiện](motion.mp4) · [Tư lệnh ngã, phát chậm](fall.mp4) · [Bảng hình học và cảnh báo Blender](geometry.csv) · [Clip và điểm gắn hiệu ứng sau khi nhập Unity](unity.csv)

| Quốc gia | Cận cảnh | Toàn bàn | Nhân vật | Góc nhìn |
|---|---|---|---|
| Hoa Kỳ | [LOD0](usa-0.jpg) | [LOD2](usa-2.jpg) | [Chân dung](usa-faces.jpg) | [Đa góc](usa-views.jpg) |
| Liên Xô | [LOD0](soviet_union-0.jpg) | [LOD2](soviet_union-2.jpg) | [Chân dung](soviet_union-faces.jpg) | [Đa góc](soviet_union-views.jpg) |
| Anh | [LOD0](united_kingdom-0.jpg) | [LOD2](united_kingdom-2.jpg) | [Chân dung](united_kingdom-faces.jpg) | [Đa góc](united_kingdom-views.jpg) |
| Đức | [LOD0](germany-0.jpg) | [LOD2](germany-2.jpg) | [Chân dung](germany-faces.jpg) | [Đa góc](germany-views.jpg) |
| Pháp | [LOD0](france-0.jpg) | [LOD2](france-2.jpg) | [Chân dung](france-faces.jpg) | [Đa góc](france-views.jpg) |
| Trung Quốc | [LOD0](china-0.jpg) | [LOD2](china-2.jpg) | [Chân dung](china-faces.jpg) | [Đa góc](china-views.jpg) |
| Nhật Bản | [LOD0](japan-0.jpg) | [LOD2](japan-2.jpg) | [Chân dung](japan-faces.jpg) | [Đa góc](japan-views.jpg) |
| Hàn Quốc | [LOD0](south_korea-0.jpg) | [LOD2](south_korea-2.jpg) | [Chân dung](south_korea-faces.jpg) | [Đa góc](south_korea-views.jpg) |
| Ấn Độ | [LOD0](india-0.jpg) | [LOD2](india-2.jpg) | [Chân dung](india-faces.jpg) | [Đa góc](india-views.jpg) |
| Israel | [LOD0](israel-0.jpg) | [LOD2](israel-2.jpg) | [Chân dung](israel-faces.jpg) | [Đa góc](israel-views.jpg) |

## Bản chơi thử

- Android 15 giả lập đã cài bản VN-13, cập nhật trực tiếp lên 0.13.1-preview và chơi tới lượt 3 trong trận Hoa Kỳ gặp Việt Nam. [Ảnh sau khi máy trả lời](android.png). Chưa thử điện thoại thật.
- Windows x64 đã giải nén ZIP, chạy LacHong.exe với WebView2, mở video hướng dẫn, đi một nước và nhận phản hồi của AI. Đã so SHA-256 của 610 tệp game trong từng gói với bộ đóng gói.
- Chrome đã chạy [8 bài học, 12 thế cờ, 121 mẫu và hoạt cảnh, hai bản phát lại](interaction.json) và [6 tình huống vận chuyển](transport-board.json) gồm cả tải lại và tua ván.

## Kiểm tra

- Blender đã xuất 110 FBX mới và 390 clip. Trong nhóm này, LOD0 tối đa 29.184 tam giác, LOD2 tối đa 2.752. Sai lệch tiếp đất lớn nhất đo tại chân, thân và găng tay ở khung cuối khi ngã là 1,2 mm. Bảng hình học giữ lại các cảnh báo, gồm vùng UV dùng chung và đỉnh trùng.
- Unity đã nhập đủ 121 cặp mẫu thường và nâng cấp. So khớp tên clip, điểm gắn hiệu ứng và ba bộ kết xuất của mỗi mẫu. Kiểm tra trục hướng bằng điểm gắn súng của 88 mẫu người và điểm thoát khói của 132 mẫu phương tiện. Sở chỉ huy không dùng hai điểm này.
- Chạy `python Tools/verify_roster13.py` sau khi Unity dựng các gói. Khi đang chạy `python Tools/serve.py`, dùng `node Tools/board13.cjs` để chụp lại trận thử.

| Tự đấu 100 trận mỗi chế độ | Đỏ thắng | Xanh thắng | Hòa | Chưa kết thúc |
|---|---:|---:|---:|---:|
| Cổ điển | 1 | 2 | 97 | 0 |
| Tối giản | 1 | 0 | 99 | 0 |
| Chiến thuật | 37 | 50 | 13 | 0 |
| Chiến thuật nâng cao | 43 | 31 | 26 | 0 |

Tỷ lệ hòa ở Cổ điển và Tối giản vẫn cao trong đợt tự đấu này. VN-13-1 không điều chỉnh AI.
