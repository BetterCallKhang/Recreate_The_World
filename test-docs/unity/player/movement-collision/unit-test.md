# Unit Test - Unity Player / Movement & Collision

## Thông tin

- Feature: `player`
- Function: `movement-collision`
- Cấp độ: Unit (EditMode)
- Loại: Functional
- Đối tượng kiểm thử: N/A (hành vi vật lý & phím bấm nằm ở `PlayerMovement` `MonoBehaviour` và Unity `Physics2D`)
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Ghi nhận rõ ràng: `PlayerMovement` và va chạm tường sử dụng trực tiếp `Rigidbody2D`, `Collider2D`, `TilemapCollider2D` và `Input System`, nên được kiểm thử ở cấp **Integration / System (PlayMode & Manual Playtest)** thay vì ép thành EditMode Unit Test.
- Phần vòng đời `Pause / Resume` khóa trạng thái game liên quan đã được kiểm thử EditMode ở `GameStateMachineTests` và `GameManagerTests`.

## Môi trường và giả lập

- Test framework: Unity Test Framework (EditMode)

## Dữ liệu mẫu

- Không áp dụng cho Unit Test thuần.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-UNI-MV-001 | Di chuyển vật lý và va chạm tường không test ở cấp EditMode thuần | N/A | N/A | Chuyển sang kiểm thử ở `integration-test.md` và `system-test.md` (PlayMode) | Functional | P2 | N/A | N/A (phụ thuộc Physics2D/MonoBehaviour) |

## Chi tiết case

### UT-UNI-MV-001 - Lý do N/A ở cấp Unit Test

- Ghi chú:
  - Theo quy ước `test-docs/README.md`, case không áp dụng ở cấp Unit phải ghi rõ `N/A` và nêu lý do, không giả lập tràn lan `Rigidbody2D`.

## Lệnh chạy

```text
Không áp dụng (xem system-test.md để chạy PlayMode thủ công).
```

## Ghi chú

- Chi tiết test di chuyển WASD, phím mũi tên và va chạm xem tại `system-test.md` và sheet `P03_Move_Collision` của `Report5_Test Report.xlsx`.
