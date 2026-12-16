# System Test - Unity Player / Movement & Collision

## Thông tin

- Feature: `player`
- Function: `movement-collision`
- Cấp độ: System
- Loại: Functional / Usability
- Đối tượng kiểm thử: Điều khiển di chuyển và va chạm của nhân vật trong game (black-box)
- Môi trường: Unity Editor PlayMode / Windows Build
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Kiểm thử di chuyển 4 hướng bằng phím `WASD`, 4 hướng bằng phím mũi tên, đi chéo chuẩn hóa tốc độ, bấm 2 phím ngược nhau, va chạm tường, trượt góc 90 độ và biên bản đồ.

## Điều kiện môi trường

- Unity Editor `6000.3.29f1` (PlayMode) hoặc Windows Standalone Build.

## Dữ liệu mẫu

- Phím `W/A/S/D`, phím mũi tên `Up/Down/Left/Right`, tổ hợp đi chéo `W+D`, `W+A`, `S+D`, `S+A`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-UNI-MV-001 | Di chuyển 4 hướng bằng phím `W, S, A, D` | Player đã spawn trong map | 1. Nhấn giữ lần lượt W, S, A, D. 2. Thả phím. | W, S, A, D | Đi mượt đúng 4 hướng, thả phím dừng ngay không bị trôi | <điền khi chạy> | <video/log> | Planned |
| ST-UNI-MV-002 | Di chuyển 4 hướng bằng phím mũi tên | Player đã spawn trong map | 1. Nhấn giữ lần lượt Lên, Xuống, Trái, Phải. 2. Thả phím. | Up, Down, Left, Right | Đi mượt đúng 4 hướng cùng tốc độ với WASD, thả phím dừng ngay | <điền khi chạy> | <video/log> | Planned |
| ST-UNI-MV-003 | Đi chéo không bị tăng tốc nhanh hơn đi thẳng | Khu vực trống trong map | 1. Đi ngang 1 đoạn rồi đi chéo cùng khoảng cách. | `W+D`, `W+A`, `S+D`, `S+A` | Tốc độ đi chéo bằng tốc độ đi thẳng (đã chuẩn hóa vector) | <điền khi chạy> | <log> | Planned |
| ST-UNI-MV-004 | Bấm đồng thời 2 phím ngược nhau (`A+D` hoặc `W+S`) | Player trong map | 1. Giữ `A+D` cùng lúc, rồi thả 1 phím. 2. Lặp với `W+S`. | `A+D`, `W+S` | Đứng yên sạch sẽ không rung giật sprite; thả 1 phím đi ngay theo phím còn lại | <điền khi chạy> | <log> | Planned |
| ST-UNI-MV-005 | Va chạm tường, trượt góc 90 độ và biên bản đồ không xuyên/kẹt | Map có tường Tilemap và góc 90 độ | 1. Đâm thẳng 4 phía tường 3s. 2. Đi chéo dọc tường và ép vào 4 góc trong. 3. Spam phím ở mép map. | WASD / mũi tên liên tục | Không xuyên tường, trượt mượt dọc tường, thoát góc dễ dàng, không rơi khỏi map | <điền khi chạy> | <video/log> | Planned |

## Chi tiết case

### ST-UNI-MV-005 - Kiểm tra va chạm tường và góc

- Steps:
  1. Đi thẳng vào tường trên/dưới/trái/phải và giữ phím 3 giây.
  2. Đi chéo dọc tường và chui vào góc 90 độ rồi quay ra.
- Expected:
  - Nhân vật bị chặn đúng biên tường, trượt êm, không kẹt collider.

## Ghi chú

- Khớp trực tiếp sheet `P03_Move_Collision` (`TC-MV-001`..`TC-MV-009`) trong `Report5_Test Report.xlsx`.
