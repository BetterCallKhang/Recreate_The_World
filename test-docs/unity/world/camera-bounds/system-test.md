# System Test - Unity World / Camera Bounds

## Thông tin

- Feature: `world`
- Function: `camera-bounds`
- Cấp độ: System
- Loại: Functional / UI
- Đối tượng kiểm thử: Camera theo nhân vật và khóa biên tại 4 cạnh, 4 góc bản đồ (black-box)
- Môi trường: Unity Editor PlayMode / Windows Build
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Kiểm tra camera bám mượt ở tâm map, không hở nền đen/trống ở 4 cạnh và 4 góc, không rung giật khi đi từ góc quay vào giữa, và căn giữa phòng nhỏ.

## Điều kiện môi trường

- Game View tỷ lệ 16:9 (`960x540` / `1920x1080`).

## Dữ liệu mẫu

- Di chuyển nhân vật ra 4 cạnh (Trái/Phải/Trên/Dưới) và 4 góc (TL/TR/BL/BR).

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-UNI-CAM-001 | Camera bám mượt nhân vật ở vùng giữa bản đồ | Player ở giữa map | 1. Chạy tự do 8 hướng rồi dừng đột ngột. | Di chuyển 8 hướng | Camera bám êm, không rung giật hay vọt quá đà | <điền khi chạy> | <video> | Planned |
| ST-UNI-CAM-002 | Camera khóa chặt tại 4 cạnh và 4 góc không hở viền đen | Map lớn hơn khung nhìn | 1. Đi sát 4 cạnh và ép sát 4 góc TL/TR/BL/BR. 2. Lắc nhẹ nhân vật ở góc rồi đi ngược vào giữa. | 4 cạnh & 4 góc | Không hở bất kỳ phần nền trống nào ngoài map; quay vào giữa bám lại êm không giật | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-CAM-003 | Map nhỏ hơn khung nhìn được căn giữa ổn định | Phòng nhỏ hơn `960x540` | 1. Di chuyển vòng quanh phòng nhỏ. | Phòng nhỏ | Camera giữ cố định ở tâm phòng, không giật qua lại | <điền khi chạy> | <video> | Planned |

## Chi tiết case

### ST-UNI-CAM-002 - Kiểm tra 4 cạnh và 4 góc bản đồ

- Expected:
  - 0% vùng đen ngoài Tilemap bị lộ ở mọi cạnh và góc.

## Ghi chú

- Khớp trực tiếp sheet `P04_Camera_Bounds` (`TC-CM-001`..`TC-CM-006`) trong `Report5_Test Report.xlsx`.
