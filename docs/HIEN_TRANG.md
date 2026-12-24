# PVZ_MVS · Báo cáo rà soát dự án

> Đây là bản rà soát trước Sprint 1. Xem [tiến độ sau sửa](PROGRESS.md) và [các mục đã xử lý](ROADMAP.md) để biết tình trạng mới nhất.

Mốc đối chiếu là nhánh `main`, commit `6f9285e` ngày 29/09/2026, cộng hai scene đang sửa trên máy và bộ tài liệu `docs/` ngày 03/12/2026 chưa được Git theo dõi. Đánh giá dựa trên mã, dữ liệu Unity, phép tính hình học và log có sẵn. Chưa chạy lại Editor, trình duyệt hoặc bản trên itch.io trong lần rà soát này.

**Dự án đã có một màn chơi với đủ luồng từ menu tới kết quả. Chưa nên chốt nghiệm thu vì làn dưới cùng có thể khiến trận không kết thúc.** Ưu tiên kiểm tra điều kiện thua, sát thương và tương tác trước khi mở rộng nội dung.

## Phạm vi và kiến trúc

Đã rà 40 tệp C# trong `Assets/Scripts`, 7 định nghĩa dữ liệu trong `Assets/ScriptableObjects`, 9 asset dữ liệu, 10 prefab và 4 scene trong `Assets/Scenes`. Đã đối chiếu GUID script dự án, tham chiếu nội bộ, cấu hình build, input, vật lý, tài liệu gốc, `Context/`, `docs/` và lịch sử Git. Không phát hiện fileID nội bộ bị đứt trong nhóm scene và prefab này. Trường bỏ trống và component đặt sai đối tượng vẫn có thể gây lỗi.

Unity 6000.5.6f1, 2D URP, C#, Input Handling đặt Both. [Build Settings](../ProjectSettings/EditorBuildSettings.asset) và hai profile Windows/Web dùng chung danh sách scene. Bootstrap và GamePlay chỉ có camera, nằm ngoài bản build. Thư mục All_Script_Recovery ngoài Assets chứa 17 tệp đuôi .cs, một số có dữ liệu nhị phân. Không tính mã phục hồi, ví dụ TMP và scene mẫu URP vào tính năng game. Riêng SunText đang gắn EnvMapAnimator từ ví dụ TMP nên cần kiểm tra trước khi dọn thư mục mẫu.

| Luồng | Hiện trạng trên ổ đĩa |
|---|---|
| [MainMenu](../Assets/Scenes/MainMenu.unity) | Play gọi PlayGame để mở MainGamePlay. Quit gọi QuitGame. Có hai MainMenuUI trên Base và MainMenuBG, cần xác định đối tượng giữ callback trước khi gỡ bản dư. |
| [MainGamePlay](../Assets/Scenes/MainGamePlay.unity) | PlantSelectionManager sinh thẻ từ 5 asset, cho chọn hoặc bỏ chọn, Reset và Play khi có ít nhất một cây. Có 9 ô nhưng tối đa 5 lựa chọn khác nhau hiện nay. |
| Đặt cây | GridManager tạo 45 ô theo camera. PlantPlacement kiểm tra biên, ô trống, prefab và Sun. PlantRuntimeContext chuyển lane, ZombieManager và SunManager cho cây. |
| Chiến đấu | ShooterPlant kiểm tra làn, hai cây bắn tạo đạn đi sang phải. Zombie di chuyển sang trái, gặp cây thì tấn công. Plant và Zombie cùng dùng IDamageable. Hai loại zombie khác thông số, chưa có cơ chế mất nón riêng. |
| Wave | WaveManager gọi ZombieSpawner chọn ngẫu nhiên làn. Wave 1 sinh 10 con ngẫu nhiên Basic hoặc ConeHat, wave 2 sinh 5 ConeHat. Mỗi đợt cách nhau 2 giây giữa hai lần sinh, con đầu xuất hiện ngay. Đợi hết zombie sống mới chuyển đợt. |
| Kết quả | GameManager đi từ Preparing sang Playing rồi Won hoặc Lost. GameResultUI nhận sự kiện và hiện bảng kết quả. Cả hai bảng có Restart và Menu đã nối callback, đều khôi phục tốc độ thời gian. |

## Dữ liệu đang được sử dụng

Khởi đầu với 100 Sun. SunFlower cộng trực tiếp vào số dư. Chưa có Sun rơi, nhặt thủ công, xẻng hoặc thời gian hồi thẻ dùng chung.

| Cây | Sun | HP | Hành vi theo mã và asset |
|---|---:|---:|---|
| SunFlower | 50 | 200 | +50 mỗi 10 giây |
| PeaShooter | 100 | 200 | 20 sát thương mỗi giây nếu trúng |
| WallNut | 50 | 2.000 | Chặn bằng HP |
| RePeater | 1 | 250 | Hai viên 220 cách nhau 0,2 giây mỗi chu kỳ 1 giây |
| PotatoMine | 25 | 100 | Dữ liệu ghi 900 sát thương, 5 giây chuẩn bị và 20 giây hồi. Hai bộ đếm chưa được dùng và prefab nổ thiếu collider. |

Basic có 300 HP, đánh 25 mỗi giây, tốc độ 0,2. ConeHat có 500 HP, đánh 30 mỗi giây, tốc độ 0,3. Sát thương lý thuyết của RePeater gấp 22 lần PeaShooter với giá bằng 1/100. Chỉ cần 45 Sun là đủ phủ mọi ô bằng RePeater. Ngược lại, nếu chỉ chọn PeaShooter thì mua một cây là hết Sun và không thể tạo thêm. Chưa có căn cứ coi các giá trị này là cân bằng cuối cùng.

## Thứ tự xử lý và tiêu chí nghiệm thu

### P0 · Trận có thể bị kẹt

[GridManager](../Assets/Scripts/Grid/GridManager.cs) và [scene](../Assets/Scenes/MainGamePlay.unity#L5413) cho camera Y = 2,5, chiều cao 10, gốc lưới Y = −2,1 và chiều cao ô 1,67076. Tâm 5 làn từ dưới lên lần lượt là −1,265 / 0,406 / 2,077 / 3,748 / 5,418. GameOverZone có tâm Y = 2,5 và cao 5, nên chỉ phủ đoạn [0, 5]. Collider zombie cao 1. Làn 0 hụt khoảng 0,765 đơn vị, làn 4 chỉ giao khoảng 0,082.

Nếu zombie làn 0 vượt qua phòng tuyến, nó tiếp tục đi sang trái. [Zombie](../Assets/Scripts/Zombies/Zombie.cs) chỉ hủy đăng ký khi bị hủy. [WaveManager](../Assets/Scripts/Managers/WaveManager.cs) đợi số zombie sống về 0. Vì vậy trận có thể không báo thua và không chuyển wave. Đây là suy luận từ cấu hình, chưa tái hiện trong Play Mode.

**Sửa trước** bằng cách lấy biên trái và toàn bộ chiều cao từ Grid để đặt vùng thua. Kiểm thử riêng từng loại zombie trên mỗi làn, tổng cộng 10 ca. Mỗi ca bỏ trống sân phải báo thua đúng một lần. Sau đó kiểm tra dọn đủ 15 con để thắng, chơi lại và về menu từ cả hai kết quả.

### P1 · Tính đúng của chiến đấu, thao tác và cân bằng

| Vấn đề | Việc làm và cách xác nhận |
|---|---|
| [PotatoMine](../Assets/Scripts/Plants/PotatoMine.cs#L51) gọi Die với mọi trigger. [Explosion.prefab](../Assets/Prefabs/Projectiles/Explosion.prefab#L10) chỉ có Transform, SpriteRenderer và script. [Explosion.cs](../Assets/Scripts/Projectiles/Explosion.cs#L22) phụ thuộc trigger, lặp qua từng component rồi hủy kể cả khi không gặp zombie. | Lọc zombie theo đối tượng cha, khóa nổ một lần, chọn truy vấn vùng khi nổ hoặc cấu hình collider phù hợp. Mỗi zombie chỉ nhận sát thương một lần dù có nhiều collider. Thử đạn đi qua, hai zombie cùng vùng và một con ngoài vùng. Chốt có áp dụng 5 giây chuẩn bị hay không. |
| [RePeater](../Assets/Prefabs/Plants/RePeater.prefab#L124) có collider trên FirePoint mang tag Untagged. [Zombie](../Assets/Scripts/Zombies/Zombie.cs#L102) kiểm tra tag trước khi tìm cây cha. | Đưa collider về gốc Plant hoặc nhận diện theo component cha. Xác nhận cả hai zombie dừng, ăn và đi tiếp khi cây chết. Chỉnh lại [giá và sát thương](../Assets/ScriptableObjects/PlantData/RePeaterData.asset#L16) rồi thử đội hình có và không có SunFlower. |
| [PlantPlacement](../Assets/Scripts/Managers/PlantPlacement.cs#L19) nhận chuột trái dù có UI và chưa xét Playing. Lựa chọn vẫn giữ sau khi đặt. Dừng thời gian chưa chặn input. | Chặn khi con trỏ trên UI hoặc ngoài Playing, bổ sung hủy chọn. Bấm thẻ, bảng kết quả, ô đã có cây hoặc ô thiếu tiền đều không được tạo cây hay trừ Sun. |
| [ShooterPlant](../Assets/Scripts/Plants/ShooterPlant.cs#L56) chỉ xét có zombie cùng làn, kể cả phía sau. AttackRange của cả hai asset bằng 0 và chưa được đọc. | Chỉ bắn khi có mục tiêu phía trước. Quy định rõ 0 có nghĩa là không giới hạn hay phải nhập tầm bắn. Thử mục tiêu phía sau, phía trước và khác làn. |
| [WaveManager](../Assets/Scripts/Managers/WaveManager.cs#L75) chuyển Idle khi dữ liệu lỗi hoặc spawn thất bại, trong lúc GameManager vẫn Playing và bảng chọn đã ẩn. | Kiểm tra cấu hình trước khi khóa lựa chọn và cho phép phục hồi nếu spawn lỗi. Đây là rủi ro khi sửa dữ liệu, hai wave hiện tại đều có entry. |

### P2 · Giao diện và WebGL

1. Cả 5 trường Icon đều trống. [Prefab thẻ](../Assets/Prefabs/UI/PlantSelectionCardUI.prefab#L649) thiếu backgroundImage nên màu chọn không đổi theo mã. Cả 9 slot cũng bỏ trống emptyVisual và filledVisual. Gán icon, kiểm tra chọn, bỏ chọn, reset và trạng thái thiếu Sun. Các prefab cây và zombie vẫn dùng hình cơ bản dù Arts có 4 ảnh cây.
2. Hai Canvas đã đổi sang Scale With Screen Size, 1920×1080, Expand. Các thay đổi anchor và Quit đúng với CHANGELOG. Lưới lại phụ thuộc aspect khi khởi tạo, nền có transform cố định. Tính theo mã, gốc X đổi từ −0,235 ở 1920×1080 sang −1,000 ở 960×600. Kiểm tra bốn góc, tâm, ranh giới ô và đổi kích thước giữa trận. Đo độ lệch thực tế trước khi chỉnh nền hoặc camera.
3. Log cục bộ Editor.log dòng 6160 ghi WebGL build thành công lúc 16:51 ngày 03/12/2026, sau khi lưu scene khoảng 16:08. Profile Web bật Development. BuildProd có bản Windows từ tháng 8. Chưa xác nhận bản public đang chạy cùng nội dung. Kiểm tra bản Web mới sau sửa P0/P1, rồi mới ưu tiên tự động hóa xuất bản. Chưa thấy script butler hoặc workflow deploy trong dự án.

### P3 · Hoàn thiện và bảo trì

- Ưu tiên phản hồi khi đặt cây, chỉ báo wave và pause. Sau đó bổ sung sprite, animation, âm thanh và màn mới. Audio và Animations hiện trống.
- Đổi SunDisplay sang sự kiện khi số dư thay đổi. Dọn CardDisplay trống, Update rỗng, log mỗi lần click và các trường thừa. ZombieSpawner đang tự tìm GridManager do ô Inspector trống. Gán trực tiếp để rõ phụ thuộc.
- Có Unity Test Framework nhưng chưa thấy bộ test riêng. Thêm Edit Mode cho tọa độ ô và số dư, Play Mode cho vùng thua, nổ, trồng lại sau khi cây chết và vòng lặp kết quả. Đo hiệu năng WebGL trước khi quyết định dùng pool.

## Đồng bộ tài liệu

- [Context cũ](../PVZ_MVS_Project_Context.md) và thư mục Context dừng ở ShooterPlant. Mốc 25% không còn phản ánh mã hiện hành.
- [GDD](GDD.md) dùng 3 mốc, [PROGRESS](PROGRESS.md) dùng 6. Nên theo tên tính năng khi so sánh. Nền tảng đã có, gameplay và UI đã tích hợp nhưng còn chờ nghiệm thu, WebGL đã có bằng chứng build, art và audio còn thiếu.
- [ROADMAP](ROADMAP.md) nhận diện đúng các vấn đề input và mìn nhưng thiếu lỗi vùng thua, collider RePeater và chênh lệch kinh tế. Đưa ba mục này vào đợt sửa đầu. [CHANGELOG](CHANGELOG.md) mô tả đúng phần sửa UI trên máy. Cần lưu hai scene và tài liệu vào Git khi đã rà xong thay đổi.
