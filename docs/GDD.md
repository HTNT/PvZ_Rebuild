# PVZ_MVS — Game Design Document

**Version:** 0.3 · **Updated:** 2026-12-24 · [Features](#feature-index) · [Decisions](#decisions) · [Change log](#change-log) · [Progress](PROGRESS.md)

## Summary
PVZ_MVS là game thủ thành theo làn (lane-based Tower Defense) lấy cảm hứng từ *Plants vs. Zombies*, xây dựng bằng Unity theo kiến trúc OOP/SOLID và dữ liệu ScriptableObject. Người chơi chọn tối đa 9 loại cây đầu màn, thu thập Sun để trồng cây trên lưới 5 hàng × 9 cột nhằm ngăn chặn các đợt Zombie tiến từ phải sang trái vào nhà. Một màn chơi kết thúc khi người chơi vượt qua toàn bộ Wave (Thắng) hoặc để Zombie chạm vào `GameOverZone` bên trái (Thua).

| | |
|---|---|
| Genre and camera | 2D Lane-based Tower Defense, Camera Orthographic (`size: 5`) |
| Platforms and input | PC (Windows) & WebGL (`960x600` trên itch.io); Chuột / UI Click |
| Engine | Unity `6000.5.6f1` (2D URP, C#) |
| Scope | Prototype / MVP chơi được trên WebGL |
| References | *Plants vs. Zombies* (lưới 5×9, Sun economy, seed selection đầu trận) |

## Pillars
1. **Dữ liệu tách biệt khỏi logic.** Mọi thông số cây, zombie và wave nằm trong `ScriptableObject` (`Assets/Scripts/Data/`), cho phép thêm biến thể mới mà không sửa code cốt lõi.
2. **Vòng lặp thủ thành rõ ràng.** Chọn đội hình đầu trận → quản lý Sun → bố trí phòng thủ trên 5 làn → chống đỡ theo Wave.
3. **Sẵn sàng chơi trên WebGL.** Giao diện co giãn chuẩn theo `1920x1080` (`Expand`) để hiển thị đúng trên cả màn hình lớn lẫn khung nhúng `960x600` của itch.io.

## Core loop
```
Chọn tối đa 9 cây → Bắt đầu Wave → Thu/tiêu Sun trồng cây theo làn → Tiêu diệt Zombie → Vượt hết Wave (Win) / Zombie lọt nhà (Game Over)
```

## Kinh tế và thao tác trong trận

Người chơi bắt đầu với 100 Sun. Trong 15 giây chuẩn bị và thời gian chiến đấu, hệ thống cộng 50 Sun mỗi 5 giây. Nếu chưa chi tiền, người chơi có 250 Sun khi wave đầu bắt đầu. SunFlower tạo thêm 50 mỗi 10 giây. Tạm dừng sẽ dừng cả thu nhập lẫn các bộ đếm.

| Cây | Giá | Hồi thẻ | Vai trò |
|---|---:|---:|---|
| SunFlower | 50 | 5 giây | Tạo thu nhập |
| PeaShooter | 100 | 4 giây | 20 sát thương mỗi giây nếu trúng |
| RePeater | 175 | 6 giây | 2 viên cách nhau 0,2 giây, mỗi viên 20 sát thương |
| WallNut | 50 | 12 giây | Chặn đường, 2.000 HP |
| PotatoMine | 25 | 20 giây | Chuẩn bị 5 giây, nổ 900 sát thương trong bán kính 1 |

- Chọn thẻ, rê chuột để xem vị trí và bấm trái để trồng. Màu đỏ báo không thể trồng hoặc đánh dấu cây sắp đào. Phím chuột phải hủy lựa chọn.
- Thẻ mờ khi thiếu tiền hoặc chưa hồi. Đếm ngược trên thẻ thay cho giá trong lúc hồi. Đào bằng Shovel không hoàn tiền, không kích nổ và không xóa hồi thẻ.
- Hai cây bắn chỉ tìm mục tiêu còn sống phía trước cùng làn. AttackRange bằng 0 cho phép kiểm tra hết làn. Zombie đội nón mất hình nón khi HP còn 300 trở xuống, giữ nguyên chỉ số di chuyển và tấn công.
- Wave 1 sinh 10 địch, wave 2 sinh 5. Thanh trên HUD thể hiện số đã sinh. Cần dọn hết địch còn sống để vượt đợt. Esc hoặc Pause mở menu, Resume tiếp tục, Main menu về màn đầu.

## Feature index

| Feature | Status | Scope | Summary | Docs |
|---|---|---|---|---|
| Grid & Placement | implemented | MVP | Lưới 5×9, chuyển đổi tọa độ thế giới ↔ ô, đặt cây khi đủ Sun | — |
| Plants Roster | implemented | MVP | 5 loại cây: `PeaShooter`, `SunFlower`, `WallNut`, `PotatoMine`, `RePeater` | — |
| Zombies & Combat | implemented | MVP | 2 loại zombie (`BasicZombie`, `ConeHatZombie`), đạn đậu & vụ nổ `IDamageable` | — |
| Wave Spawning | implemented | MVP | Sinh zombie theo `WaveData` (`Wave1`, `Wave2`) qua `WaveManager` & `ZombieSpawner` | — |
| Sun Economy | implemented | MVP | Quản lý tài nguyên Sun và hiển thị HUD (`SunManager`, `SunDisplay`) | — |
| Plant Selection & HUD | implemented | MVP | Chọn cây đầu trận, thanh 9 ô đã chọn; icon, hồi thẻ, xem trước, xẻng, tạm dừng, tiến độ wave | — |
| Menu & Game Loop | implemented | MVP | `MainMenu` (Play/Quit), màn hình Win/GameOver và nút Restart | — |
| Audio & Animation | idea | later | SFX chiến đấu, nhạc nền và animation cho cây/zombie | — |

## Milestones
1. **M1, Core Architecture:** Hoàn thành Grid 5×9, `PlantData`/`ZombieData` SO · done when: đặt cây đúng tâm ô và đọc dữ liệu từ `.asset`.
2. **M2, Playable Core Loop:** Đủ 5 cây, 2 zombie, 2 wave, thắng/thua/restart · done when: chơi trọn vẹn một màn từ `MainMenu` đến `Win`/`GameOver`.
3. **M3, WebGL Release Ready:** UI không vỡ trên `960x600`, quy trình push tự động lên itch.io · done when: mở link WebGL chơi bình thường, không tràn/cắt UI.

## Decisions

| ID | Date | Decision | Alternatives considered | Why | Affects |
|---|---|---|---|---|---|
| D-001 | 2026-08-05 | Dùng `ScriptableObject` cho toàn bộ data Plant/Zombie/Wave | Hardcode trong Prefab hoặc JSON | Dễ cân bằng thông số trong Inspector và mở rộng biến thể mới | Plants Roster, Zombies & Combat, Wave Spawning |
| D-002 | 2026-12-03 | Đặt `CanvasScaler` thành `Scale With Screen Size` (`1920x1080`, `Expand`) và neo lại Anchor UI | Đổi WebGL resolution về `960x540` nhưng giữ `Constant Pixel Size` | `Constant Pixel Size` làm UI tràn/cắt nặng trên WebGL `960x600`; `Expand` giữ đúng tỷ lệ trên mọi độ phân giải | Plant Selection & HUD, Menu & Game Loop |

## Xác minh còn lại

Hai profile Windows và Web dùng MainMenu và MainGamePlay. Cần kiểm tra trực quan trên bản WebGL mới và chơi thử với nhiều đội hình trước khi chốt độ khó.

## Change log
**0.3 (2026-12-24)** Cập nhật kinh tế, giao chiến, công cụ và HUD theo Sprint 2–3.

**0.2 (2026-12-03):** Đồng bộ GDD theo code thực tế (5 cây, 2 zombie, 2 wave, MainMenu + MainGamePlay); log D-002 sửa vỡ UI WebGL.
**0.1 (2026-08-04):** Khởi tạo dự án với hệ thống Grid 5×9 và kiến trúc ScriptableObject (D-001).
