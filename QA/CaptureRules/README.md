# Kiểm thử luật thế chỗ · phiên bản luật 2

Dùng bản WebGL dựng sau VN-15B. Các gói APK và Windows đã phát hành chưa chứa cập nhật này.

## Thử trên bàn cờ

1. Từ [menu](menu.jpg), chọn [Luật thế chỗ](guide.jpg). Mỗi thẻ có video và lối vào bài thực hành. Trong ván, nút này chỉ mở phần tra cứu. Phòng IP vẫn tiếp tục khi đọc.
2. Trong Huấn luyện 05, dùng Pháo chiếm d7 ở cửa sông. Trong bài 09, phá Sở chỉ huy và kiểm tra Tư lệnh còn trên ô cũ, bị chiếu bởi quân đang khống chế ô đó.
3. Trong Giải thế cờ 25–32, thử các trường hợp không chiến, tàu đấu tàu, chiếm bờ, pháo bắn qua quân chắn, ngoài khơi, cửa sông và cầu.
4. Trong [thế 33](sea-lane.jpg), để tàu b2 bắn tại chỗ vào b4 rồi dùng tàu a3 chiếm c5. Nếu tàu thứ nhất tiến lên b4, nó sẽ chắn đường tàu thứ hai. Có thể làm lại để so sánh.

## Bằng chứng và phạm vi

- [Tự đấu](regression.txt) gồm 100 ván mỗi chế độ. Cả 400 ván kết thúc. AI kiểm thử nhanh hòa 94 ván Cổ điển, 100 Tối giản, 20 Chiến thuật và 14 Chiến thuật nâng cao. Đây là phép kiểm tra tính hợp lệ và khả năng kết thúc ván. Cần đánh giá riêng để kết luận về cân bằng.
- `node Tools/verify-academy.cjs` kiểm tra 15 video, các lối vào bài tập, thế 33 và 10 ví dụ hiển thị kết quả trên Chrome tiếng Việt và [mô phỏng cảm ứng tiếng Anh](guide-touch.jpg).
- `node Tools/verify-content.cjs --courses-only` ghi [chuỗi lệnh](interaction.json) của 17 bài huấn luyện, 33 thế cờ và kết quả xem lại hai ván mẫu. Lệnh này bỏ qua kiểm tra phòng trưng bày.
- `python Tools/check-captures.py` kiểm tra máy chủ từ chối bắn tại chỗ trái luật và khôi phục nước đi sau khi mở lại SQLite.
- `node Tools/rooms.cjs` dùng Chrome và Edge trên máy chủ phòng cục bộ cổng 8766, kiểm tra tra luật, nước đi và kết quả ở cả bốn bộ luật.
