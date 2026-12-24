# Tiến độ phát triển — PVZ_MVS

**Cập nhật lần cuối:** 2026-12-24 · **Engine:** Unity `6000.5.6f1` (2D URP) · **WebGL:** [foeht.itch.io/pvz-prototype](https://foeht.itch.io/pvz-prototype)

Tài liệu này theo dõi trạng thái thực tế của dự án dựa trên mã nguồn trong `Assets/` và lịch sử git. Xem thêm tổng quan thiết kế tại [GDD.md](GDD.md), lộ trình hoàn thiện từng phần tại [ROADMAP.md](ROADMAP.md), và nhật ký chi tiết tại [CHANGELOG.md](CHANGELOG.md).

---

## Sprint 2 và 3 · Đã hoàn thành kinh tế, chiến đấu và giao diện

Unity 6000.5.6f1 ngày 24/12/2026 chạy qua 7/7 bài. Kết quả gồm 4 bài hồi quy của Sprint 1 và 3 bài mới. Chưa kiểm tra trực quan trên trình duyệt.

Thông số và hướng dẫn thao tác nằm trong [GDD](GDD.md). Các thay đổi sau Sprint 1 gồm giá RePeater, Sun định kỳ, 15 giây chuẩn bị, hồi thẻ, thời gian chờ mìn, chọn mục tiêu, bộ sprite, preview, xẻng, menu tạm dừng và HUD wave.

Bộ [SprintOneTests](../Assets/Editor/SprintOneTests.cs) được mở rộng để chạy chung cả ba sprint. Trong Unity Test Runner, chọn EditMode rồi chọn SprintOneTests. Kết quả cục bộ lưu tại `Logs/Sprint23.xml`.

- HudFitsDesktopAndWeb mô phỏng Canvas Expand ở 1920×1080 và 960×600. Kiểm tra biên và giao nhau của thanh thẻ, cụm công cụ, các nút tạm dừng.
- ToolsCooldownAndTargets kiểm tra icon, thao tác chọn thẻ, mìn chưa sẵn sàng, xẻng, pause, hồi thẻ, thu nhập, hướng bắn, khoảng cách và nón.
- TwoWavesWithEarnedSun dùng seed 324, 3 cây tạo Sun, mìn và hai loại cây bắn. Mã kiểm thử tự chọn ô dựa vào làn có địch, không cấp tiền, không gọi sát thương trực tiếp. Một kịch bản thắng chưa đại diện cho mọi seed hay độ khó với người chơi thật.

## Sprint 1 · Đã hoàn thành phần ổn định gameplay

Unity 6000.5.6f1 chạy EditMode với EnterPlayMode trên scene thật, 4/4 bài qua ngày 24/12/2026. Chạy lại bằng Test Runner → EditMode → SprintOneTests. Kết quả máy cục bộ nằm trong `Logs/SprintOne.xml`.

| Bài kiểm thử | Kết quả |
|---|---|
| EveryLaneLosesOnce | Đặt từng loại zombie tại vùng thua theo Y của 5 làn. Cả 10 ca đều phát đúng một sự kiện thua và hiện Lose. |
| InvalidSetupAndSpawnFailure | Thiếu spawner thì không khởi động. Mất spawner giữa trận hiện Lose, Restart mở lại bảng chọn. |
| PlacementCombatAndVictory | Chặn trước trận, trên UI, ô đã trồng và sau thắng. Kiểm tra số Sun, đạn qua mìn, nổ trúng hai mục tiêu, bỏ qua mục tiêu xa, trồng lại, RePeater chịu đòn. Test tự gây sát thương diệt 15 zombie qua hai wave, xác nhận Win và về MainMenu. |
| SelectedPlantsAndSingleHitDamage | Chọn đội hình, bấm Play, chặn khi thiếu Sun, một zombie nhiều collider chịu đúng một lần sát thương, kiểm tra SunFlower, WallNut và hai cây bắn. |

Các bài chạy headless và truyền trực tiếp trạng thái con trỏ trên UI. Chưa kiểm tra chuột thật, hình ảnh ở 1920×1080 và 960×600 hoặc build WebGL sau Sprint 1. Chưa kết luận về độ khó. Bộ kiểm tra GUID báo ba tham chiếu thiếu trong ví dụ HDRP của TMP, ngoài danh sách scene build.

## Tiếp theo

Sprint 4 kiểm tra trực quan, thao tác chuột, độ khớp nền với lưới và bản WebGL mới. Sprint 5 hoàn thiện art, animation và audio. Sprint 6 mở rộng nội dung và tối ưu. Tham khảo [roadmap](ROADMAP.md).
