# Integration Test - Unity World / Camera Bounds

## Thông tin

- Feature: `world`
- Function: `camera-bounds`
- Cấp độ: Integration (PlayMode)
- Loại: Functional
- Đối tượng kiểm thử: `PlayerCameraController`, Cinemachine / Confiner2D, `MapBounds`, chuyển Scene
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử camera gắn theo đối tượng Player thực tế và cập nhật lại `MapBounds` khi chuyển giữa các scene/map khác nhau.

## Môi trường

- Unity Editor `6000.3.29f1` (PlayMode); 2 scene có kích thước `MapBounds` khác nhau.

## Dữ liệu mẫu

- Scene A (map lớn) và Scene B (phòng nhỏ / map khác kích thước).

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-UNI-CAM-001 | Chuyển từ Scene A sang Scene B cập nhật lại biên `MapBounds` mới | 2 scene có `MapBounds` riêng | Chuyển sang Scene B và đi sát 4 cạnh | Camera bám biên của Scene B ngay lập tức, không kẹt biên Scene A | Không lỗi NullReference khi đổi scene | P1 | Planned | Manual PlayMode |

## Chi tiết case

### IT-UNI-CAM-001 - Cập nhật MapBounds khi chuyển scene

- Expected:
  - Biên camera được làm mới chính xác theo bản đồ mới.

## Lệnh chạy

```text
Chạy PlayMode trong Unity Editor và di chuyển qua cổng chuyển scene
```

## Ghi chú

- Khớp `TC-CM-006` trong `Report5_Test Report.xlsx`.
