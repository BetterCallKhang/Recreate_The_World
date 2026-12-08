# System Test - <Feature / Function>

## Thông tin

- Feature: `<feature>`
- Function: `<function>`
- Cấp độ: System
- Loại: Functional / Security / Regression / Performance
- Đối tượng kiểm thử: API/hệ thống đã deploy (black-box)
- Môi trường: `<local/staging/pre-prod>`
- Tài liệu liên quan: `docs/testing.md`

## Phạm vi

- Mô tả hành vi end-to-end cần xác nhận.
- Ngoài phạm vi: `<các phần chưa kiểm thử>`.

## Điều kiện môi trường

- Base URL: `<http://...>`
- Version/commit/build: `<git sha / tag>`
- Tài khoản/dữ liệu test: `<test account/seed>`
- Công cụ: `<curl/Postman/k6/...>`

## Dữ liệu mẫu (nếu có)

- Request/input hợp lệ mẫu:
```json
{}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-<FEAT>-<FUNC>-001 | <mô tả end-to-end> | <service up, data sẵn sàng> | 1. ... 2. ... | `<input cụ thể>` | `<response/behavior quan sát được>` | <điền khi chạy> | <log/screenshot/request-id> | Planned |
| ST-<FEAT>-<FUNC>-002 | <nhóm case cùng quy tắc> | <precondition chung> | 1. Thực hiện từng subcase | Xem subcase `.1` - `.n` | Mỗi subcase có kỳ vọng cụ thể | <điền khi chạy> | <bằng chứng> | Planned |

## Chi tiết case

### ST-<FEAT>-<FUNC>-001 - <Tên case>

- Precondition:
  - ...
- Input:
  - Method/URL: `METHOD <url>`
  - Body:
```json
{}
```
- Steps:
  1. ...
  2. ...
- Expected:
  - HTTP status: `<...>`
  - Body/behavior:
    - `<field/behavior> = <value>`
- Actual:
  - <điền khi chạy>
- Evidence:
  - Request ID / log / screenshot / trace:
- Ghi chú:
  - ...

### ST-<FEAT>-<FUNC>-002 - <Tên nhóm case>

- Precondition:
  - ...
- Steps:
  1. Thực hiện từng subcase.
- Subcase:
  - `ST-<FEAT>-<FUNC>-002.1`
    - Input: `<input cụ thể>`
    - Expected: `<kỳ vọng cụ thể>`
  - `ST-<FEAT>-<FUNC>-002.2`
    - Input: `<input cụ thể>`
    - Expected: `<kỳ vọng cụ thể>`

## Ghi chú

- System test là black-box; không nhắc code nội bộ/class/method.
- Ghi rõ dữ liệu đầu vào và kết quả quan sát được.
