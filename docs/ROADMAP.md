# Lộ trình hoàn thiện game theo từng phần — PVZ_MVS

Tài liệu này chia quá trình hoàn thiện game thành **6 phần (Phases)** độc lập, có thứ tự ưu tiên từ lỗi gameplay cốt lõi → trải nghiệm WebGL/UI → Art/Audio → nội dung & tối ưu.

---

## Phần 1 — Sprint 1 · Ổn định gameplay

- [x] Tính vùng thua theo Grid cho cả 5 làn, đặt vùng ngoài cột đầu tiên.
- [x] Chuyển collider và Rigidbody2D từ FirePoint về gốc RePeater có tag Plant.
- [x] PotatoMine chỉ kích hoạt do zombie hoặc khi hết HP. Giữ cơ chế nổ ngay, không chờ mọc.
- [x] Explosion truy vấn trong bán kính 1 đơn vị tại thời điểm nổ. Mỗi zombie nhận sát thương một lần dù có nhiều collider.
- [x] Chặn đặt cây ngoài Playing và khi con trỏ trên UI. Chuột phải hủy chọn, trồng xong vẫn giữ lựa chọn.
- [x] Kiểm tra cấu hình trước khi khóa chọn cây. Nếu spawn thất bại giữa trận, mở bảng thua để chơi lại hoặc về menu.
- [x] SunDisplay cập nhật qua OnSunChanged.
- [x] Thêm [kiểm thử Unity](../Assets/Editor/SprintOneTests.cs) vào EditMode, dùng EnterPlayMode để chạy scene thực.

## Sprint 2 · Kinh tế và chiến đấu

- [x] 100 Sun ban đầu. Nhận tự động 50 mỗi 5 giây trong trận, thêm 50 mỗi 10 giây cho từng SunFlower. Có 15 giây bố trí trước đợt đầu.
- [x] RePeater giá 175 Sun, mỗi loạt 2 × 20 sát thương. Hai cây bắn chỉ chọn zombie còn sống ở phía trước cùng làn. Tầm 0 cho phép bắn tới cuối làn.
- [x] Thời gian hồi độc lập theo thẻ. Mìn cần 5 giây để sẵn sàng, không nổ khi bị đào hoặc bị phá trước lúc sẵn sàng. Quy tắc này thay cho nổ ngay ở Sprint 1.

## Sprint 3 · UI/UX

- [x] Icon và sprite cho 5 cây, hai loại địch. Đổi hình mất nón khi HP còn 300 hoặc thấp hơn. Nháy màu khi trúng đạn.
- [x] Làm mờ thẻ chưa đủ tiền hoặc đang hồi. Hiển thị giây còn lại, đánh dấu thẻ đang chọn và xem trước vị trí trên sân.
- [x] Shovel đào một cây, không hoàn tiền, giữ thời gian hồi. Chuột phải hủy công cụ hoặc lựa chọn.
- [x] Pause hoặc Esc dừng trận. Resume tiếp tục, Main menu thoát trận. Thanh wave đếm số địch đã sinh trong đợt.

## Sprint 4 · WebGL

- [ ] Kiểm tra trực quan với chuột ở 1920×1080 và 960×600, build lại WebGL.
- [ ] Kiểm tra bản phát hành, sau đó thiết lập butler và workflow triển khai nếu cần.

## Sprint 5 · Art, animation và audio

- [ ] Hoàn thiện phong cách hình ảnh, hiệu ứng và animation.
- [ ] Tạo mixer, nhạc nền và âm thanh tương tác, giao chiến, kết quả.

## Sprint 6 · Nội dung và tối ưu

- [ ] Mở rộng màn, wave, lưu tiến độ và cân bằng theo dữ liệu chơi thử.
- [ ] Đo hiệu năng, kích thước build, áp dụng pooling nếu cần và rà tài nguyên thừa.
