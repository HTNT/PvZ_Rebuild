# Nhật ký phát triển (Changelog) — PVZ_MVS

Tổng hợp các mốc phát triển thực tế từ lịch sử `git log` và các chỉnh sửa gần đây.

---

## [2026-12-24] Art UI cơ bản

- Thêm 9 sprite tại `Assets/Resources/GardenUI` cho bảng, nút, Sun, xẻng, pause và biểu tượng kết quả.
- Màn chọn cây dùng khung xanh, thẻ nền kem, bộ đếm lựa chọn và nút Reset / Start wave. Thanh cây chỉ hiện các ô đã chọn.
- Đặt nhãn Play again / Main menu cho hai bảng kết quả. Kiểu giao diện được áp dụng khi vào Play Mode bởi GardenArt và các component UI.

## [2026-12-24] Sprint 2 và 3

- Thêm 15 giây chuẩn bị và nguồn Sun định kỳ. Điều chỉnh RePeater, hướng bắn, thời gian hồi theo từng thẻ và thời gian chuẩn bị mìn.
- Bổ sung bộ 7 sprite, trạng thái mất nón, phản hồi trúng đạn, xem trước vị trí, xẻng, pause và theo dõi wave.
- Unity chạy qua 7/7 bài, gồm trận tự động thắng cả hai đợt bằng tài nguyên kiếm trong trận. Xem [kết quả và giới hạn](PROGRESS.md).

## [2026-12-24] Sprint 1 · Gameplay Stability

- Vùng thua theo lưới, sửa va chạm RePeater và sát thương vùng của PotatoMine.
- Chặn trồng xuyên UI và ngoài trận, thêm chuột phải hủy chọn. HUD Sun nhận sự kiện.
- Kiểm tra cấu hình wave trước khi khóa chọn cây, cho phép chơi lại khi lỗi spawn.
- Unity Test Runner chạy qua 4/4 bài. Xem [chi tiết kiểm thử](PROGRESS.md).

## [2026-12-03] — Sửa vỡ giao diện WebGL & Chuẩn hóa tài liệu tiến độ
- **Fix UI Responsive (`MainGamePlay.unity`, `MainMenu.unity`):**
  - Chuyển `CanvasScaler` từ `Constant Pixel Size` sang `Scale With Screen Size` (`1920x1080`, `Screen Match Mode: Expand`).
  - Neo lại `PlantSelectedPanel` lên cạnh trên `(0.5, 1)` với kích thước dương `1167.22 x 170.02`.
  - Neo `PlantSelectionPanel` vào giữa màn hình `(0.5, 0.5)` thay vì góc trên-trái với tọa độ pixel cứng.
  - Neo `SunText` lên góc trên-trái `(0, 1)`.
  - Kéo `QuitButton` trong `MainMenu.unity` lên `y = -420` để không bị rơi ra ngoài màn hình.
- **Tài liệu & Audit kỹ thuật:**
  - Tạo thư mục `docs/` (`PROGRESS.md`, `GDD.md`, `ROADMAP.md`, `CHANGELOG.md`).
  - Quét toàn bộ mã nguồn `Assets/Scripts/`, phát hiện các lỗi cần xử lý ở Phần 1: `PotatoMine` chưa lọc tag `"Zombie"`, `Explosion` tự hủy ngay ở zombie đầu tiên thay vì AOE, `PlantPlacement` chưa chặn click xuyên UI và chưa kiểm tra trạng thái `Playing`, `SunDisplay` đang polling mỗi frame.

## [2026-09-29] (`6f9285e`) — Cập nhật bổ sung
- Tinh chỉnh các thành phần gameplay và scene sau giai đoạn test.

## [2026-09-02] (`be3f7a1`) — Cập nhật kinh tế / Sun
- Điều chỉnh liên quan đến cơ chế tài nguyên (`need money -_-`).

## [2026-08-26 → 2026-08-28] (`6504d70`, `be6662a`) — Map Background & UI
- Sửa background bản đồ sân cỏ (`BGDAY`, `GameplayLawnBackground`).
- Chỉnh sửa giao diện gameplay.

## [2026-08-25] (`5f53639`, `07a9aff`, `384b6c7`) — Hoàn thiện Game Loop & MainMenu
- Hoàn thiện vòng lặp thắng/thua (`GameManager`, `GameResultUI`, `RestartButton`, `GameOverZone`).
- Bổ sung scene `MainMenu.unity` và kết nối chuyển scene sang `MainGamePlay.unity`.

## [2026-08-24] (`23a3bbb`) — Prototype cơ bản & Biến thể Plant/Zombie
- Hoàn thiện prototype game cơ bản với các biến thể cây (`PeaShooter`, `SunFlower`, `WallNut`, `PotatoMine`, `RePeater`) và zombie (`BasicZombie`, `ConeHatZombie`).
- Thiết lập dữ liệu Wave (`WaveData`, `Wave1`, `Wave2`).

## [2026-08-14 → 2026-08-22] (`3650b5a` → `0084106`) — Gameplay lõi, SunFlower, Placement & Card UI
- Xây dựng gameplay cơ bản, `SunFlower` tạo Sun, hệ thống đặt cây (`PlantPlacement`).
- Xây dựng `PlantCardUI`, `PlantSelectionCardUI`, `SelectedPlantSlotUI` và refactor `PlantRuntimeContext`.

## [2026-08-10 → 2026-08-13] (`622c1cf` → `8ec1284`) — Zombie, Projectile & Combat
- Tạo `ZombieData`, `ZombieManager`, `BasicZombie`, `PeaProjectile`, `ShooterPlant` và luồng combat cơ bản.

## [2026-08-04 → 2026-08-05] (`66f608b`, `1848c36`) — Khởi tạo Grid & PlantData
- Hoàn thiện hệ thống lưới 5×9 (`Cell`, `Grid`, `GridManager`) và kiến trúc `PlantData` ScriptableObject.
