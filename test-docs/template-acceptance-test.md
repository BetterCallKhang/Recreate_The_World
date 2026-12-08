# Acceptance Test (UAT) - <Feature / Function>

## Thông tin

- Feature: `<feature>`
- Function: `<function>`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: `<tên/vai trò>`
- Build/Version: `<tag/commit>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `docs/testing.md`

## Mục tiêu nghiệp vụ

- Mô tả giá trị nghiệp vụ người dùng cần xác nhận.

## Điều kiện tiên quyết

- Môi trường: `<staging/UAT>`
- Tài khoản/quyền: `<role/account>`
- Dữ liệu chuẩn bị: `<seed/data>`

## Dữ liệu mẫu (nếu có)

- Dữ liệu hợp lệ mẫu:
  - `<Field>: <Value>`

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-<FEAT>-<FUNC>-001 | <mô tả kịch bản> | <điều kiện> | 1. ... 2. ... | `<dữ liệu cụ thể>` | <kết quả nghiệp vụ quan sát được> | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |
| AT-<FEAT>-<FUNC>-002 | <nhóm case cùng quy tắc> | <precondition chung> | 1. Thực hiện từng subcase | Xem subcase `.1` - `.n` | Mỗi subcase có kỳ vọng cụ thể | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |

## Chi tiết case

### AT-<FEAT>-<FUNC>-001 - <Tên case>

- Precondition:
  - ...
- Input:
  - `<Field>: <Value>`
- Steps:
  1. ...
  2. ...
- Expected:
  - ...

### AT-<FEAT>-<FUNC>-002 - <Tên nhóm case>

- Precondition:
  - ...
- Steps:
  1. Thực hiện từng subcase.
- Subcase:
  - `AT-<FEAT>-<FUNC>-002.1`
    - Input: `<dữ liệu cụ thể>`
    - Expected: `<kỳ vọng cụ thể>`
  - `AT-<FEAT>-<FUNC>-002.2`
    - Input: `<dữ liệu cụ thể>`
    - Expected: `<kỳ vọng cụ thể>`

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Không có lỗi blocker/critical chưa có phương án xử lý.
- [ ] Hành vi khớp quy tắc nghiệp vụ đã thống nhất.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Viết bằng ngôn ngữ nghiệp vụ, dễ hiểu cho người không đọc code.
- Ghi rõ dữ liệu nhập và kết quả người dùng quan sát được.
