# Integration Test - Unity Player / Character Selection

## Thông tin

- Feature: `player`
- Function: `character-selection`
- Cấp độ: Integration (PlayMode)
- Loại: Functional / UI
- Đối tượng kiểm thử: `CharacterSelectionController`, `CharacterStatsConfig`, `PlayerClassSpawner`, `GameManager`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử gắn kết giữa UI chọn class (`CharacterSelectionScene`), lưu lựa chọn vào `CharacterSelectionSession` / API SaveSlot và spawn đúng nhân vật + chỉ số khi sang Gameplay scene.

## Môi trường

- Unity Editor `6000.3.29f1` (PlayMode); `CharacterSelectionScene` và Gameplay scene có trong Build Settings.

## Dữ liệu mẫu

- 3 ScriptableObject `CharacterStatsConfig`: Warrior, Archer, Mage.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-UNI-CS-001 | Chọn từng class và bấm `Start Journey` spawn đúng hình ảnh và chỉ số trong Gameplay | `CharacterSelectionScene` và Gameplay scene đã cấu hình | Chọn Warrior -> Start; lặp lại cho Archer và Mage | Scene gameplay tải đúng prefab/sprite và base stats khớp GDD của class vừa chọn | Không có `Missing Reference` hoặc lỗi Console | P1 | Planned | Manual PlayMode |
| IT-UNI-CS-002 | Bấm `Back` từ `CharacterSelectionScene` chuyển về `MainMenuScene` | Đang ở `CharacterSelectionScene` | Bấm nút `Back` | `GameState = MainMenu`, nạp `MainMenuScene` sạch lỗi | Không giữ lại instance trùng | P1 | Planned | Manual PlayMode |

## Chi tiết case

### IT-UNI-CS-001 - Chọn class sang Gameplay

- Steps:
  1. Mở `CharacterSelectionScene`, bấm Play.
  2. Chọn từng class (Warrior, Archer, Mage) -> bấm `Start Journey`.
  3. Đối chiếu hình ảnh nhân vật và chỉ số trong Inspector/HUD.
- Expected:
  - Hình ảnh và chỉ số khớp 100% class đã chọn.

## Lệnh chạy

```text
Mở CharacterSelectionScene trong Unity Editor -> bấm Play
```

## Ghi chú

- Khớp `TC-CS-004`, `TC-CS-005`, `TC-CS-006` trong `Report5_Test Report.xlsx`.
