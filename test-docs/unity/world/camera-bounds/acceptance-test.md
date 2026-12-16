# Acceptance Test (UAT) - Unity World / Camera Bounds

## Thông tin

- Feature: `world`
- Function: `camera-bounds`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Tầm nhìn bản đồ rõ ràng, dễ chịu, không làm người chơi thấy phần nền thừa ngoài bản đồ khi khám phá các góc khuất.

## Điều kiện tiên quyết

- Bản build Windows hoặc Unity PlayMode.

## Dữ liệu mẫu

- Toàn bộ 4 cạnh và 4 góc map hiện có.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-UNI-CAM-001 | Đi hết chu vi bản đồ không thấy nền đen thừa hay rung lắc khó chịu | Map có `MapBounds` | 1. Đi dọc toàn bộ viền map và 4 góc. | Di chuyển dọc biên | Hình ảnh sạch sẽ, mượt mà, nhân vật luôn nằm trong khung nhìn | <điền khi chạy> | Pass/Fail | TriLT | <ảnh> |

## Chi tiết case

### AT-UNI-CAM-001 - Nghiệm thu trải nghiệm Camera

- Expected:
  - Không lộ vùng trống ngoài map.

## Tiêu chí chấp nhận

- [ ] Tất cả 4 cạnh và 4 góc đều khóa biên chuẩn.
- [ ] Không có hiện tượng giật camera.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Dùng cho nghiệm thu `RTW-009`.
