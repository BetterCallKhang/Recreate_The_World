# System Test - Unity Player / Character Selection

## Thông tin

- Feature: `player`
- Function: `character-selection`
- Cấp độ: System
- Loại: Functional / UI
- Đối tượng kiểm thử: Màn hình chọn nhân vật trong game (black-box)
- Môi trường: Unity Editor PlayMode / Windows Build
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Kiểm thử hiển thị mặc định, chuyển đổi 3 class, khung outline, hình ảnh nhân vật khi vào game, chỉ số base và nút Back.

## Điều kiện môi trường

- Unity Editor `6000.3.29f1` hoặc bản Windows Build.

## Dữ liệu mẫu

- Warrior (200/100/15/150), Archer (120/120/20/70), Mage (100/200/25/60).

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-UNI-CS-001 | Mở màn chọn nhân vật mặc định chọn Warrior (Raito) | Mở `CharacterSelectionScene` | 1. Mở màn hình. 2. Quan sát icon, mô tả, 4 thanh chỉ số và outline. | Mặc định lúc mở | Warrior được chọn, chỉ có outline Warrior sáng, thanh chỉ số khớp Warrior | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-CS-002 | Bấm chuyển qua lại giữa 3 class cập nhật đúng icon, mô tả, thanh chỉ số và chỉ 1 outline bật | Đang ở màn chọn nhân vật | 1. Bấm Archer -> Mage -> Warrior nhanh nhiều lần. | 3 class | Mỗi lần bấm cập nhật đúng thông tin và chỉ có đúng 1 khung outline sáng | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-CS-003 | Vào game đúng hình ảnh (sprite) và chỉ số base của class đã chọn | Gameplay scene sẵn sàng | 1. Chọn lần lượt 3 class -> bấm `Start Journey`. | Warrior / Archer / Mage | Hình ảnh và chỉ số base khi vào game khớp 100% class đã chọn | <điền khi chạy> | <screenshot> | Planned |

## Chi tiết case

### ST-UNI-CS-003 - Kiểm tra hình ảnh và chỉ số trong game

- Expected:
  - Raito, Zakor, Yuui xuất hiện đúng ngoại hình và chỉ số gốc theo GDD.

## Ghi chú

- Khớp trực tiếp sheet `P02_CharSelection` trong `Report5_Test Report.xlsx`.
