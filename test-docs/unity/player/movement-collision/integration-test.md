# Integration Test - Unity Player / Movement & Collision

## Thông tin

- Feature: `player`
- Function: `movement-collision`
- Cấp độ: Integration (PlayMode)
- Loại: Functional / Regression
- Đối tượng kiểm thử: `PlayerMovement`, `CharacterAnimator`, `GameInputReader`, `Rigidbody2D`, `Collider2D`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử phối hợp giữa `GameInputReader` (Input System), `PlayerMovement` (chuẩn hóa vector đi chéo, khóa input khi mở UI), `CharacterAnimator` (4 hướng Run/Idle) và `TilemapCollider2D`.

## Môi trường

- Unity Editor `6000.3.29f1` (PlayMode); scene có Player prefab và Tilemap tường/góc 90 độ.

## Dữ liệu mẫu

- Tốc độ cơ bản theo class: Warrior `10`, Archer `9`, Mage `8`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-UNI-MV-001 | Mở UI/Pause qua `GameInputReader` lập tức dừng nhân vật về vận tốc `(0,0)` | Nhân vật đang giữ phím di chuyển | Giữ `W`/`D` đồng thời mở Pause/UI -> bấm WASD khi UI mở -> đóng UI | Vận tốc về `(0,0)` ngay khi mở UI; đóng UI di chuyển lại bình thường | `CharacterAnimator` chuyển về trạng thái `Idle` | P1 | Planned | Manual PlayMode |
| IT-UNI-MV-002 | Đồng bộ `PlayerMovement` với `CharacterAnimator` 4 hướng | Player prefab có `CharacterAnimator` | Di chuyển lần lượt Lên/Xuống/Trái/Phải rồi thả phím | Animation `Run` khớp hướng đi; thả phím giữ đúng hướng nhìn cuối ở `Idle` | Không lỗi Animator parameter | P1 | Planned | Manual PlayMode |

## Chi tiết case

### IT-UNI-MV-001 - Khóa input gameplay khi mở UI

- Steps:
  1. Bấm Play trên scene gameplay, giữ phím di chuyển.
  2. Mở màn Pause/UI, tiếp tục bấm WASD và mũi tên.
  3. Đóng UI và di chuyển lại.
- Expected:
  - Nhân vật đứng yên hoàn toàn khi UI mở và không bị kẹt phím khi đóng UI.

## Lệnh chạy

```text
Mở scene gameplay trong Unity Editor -> bấm Play
```

## Ghi chú

- Khớp với `TC-MV-004` và `TC-MV-006` trong `Report5_Test Report.xlsx`.
