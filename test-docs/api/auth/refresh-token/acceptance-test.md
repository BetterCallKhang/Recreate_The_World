# Acceptance Test (UAT) - Auth / Refresh Token

## Thông tin

- Feature: `auth`
- Function: `refresh-token`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Phiên chơi được làm mới mượt mà khi access token hết hạn mà người chơi không bị đăng xuất đột ngột, trừ khi tài khoản bị khóa hoặc refresh token đã hết hạn.

## Điều kiện tiên quyết

- Môi trường: Local dev (API + DB).

## Dữ liệu mẫu

- Tài khoản test active đã đăng nhập.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-AUTH-REF-001 | Làm mới phiên đăng nhập hợp lệ mà không phải nhập lại mật khẩu | Đang có refresh token còn hạn | 1. Thực hiện làm mới token. 2. Tiếp tục thao tác gọi dữ liệu nhân vật. | Refresh token hợp lệ | Người dùng tiếp tục sử dụng bình thường | <điền khi chạy> | Pass/Fail | TriLT | <log> |
| AT-AUTH-REF-002 | Tài khoản bị khóa không thể gia hạn phiên | Admin đã khóa tài khoản | 1. Gửi yêu cầu refresh với token cũ. | Refresh token của tài khoản bị khóa | Bị từ chối truy cập với thông báo tài khoản bị vô hiệu hóa | <điền khi chạy> | Pass/Fail | TriLT | <log> |

## Chi tiết case

### AT-AUTH-REF-001 - Gia hạn phiên hợp lệ

- Expected:
  - Phiên hoạt động liên tục, không yêu cầu đăng nhập lại.

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Không cho phép tài khoản bị khóa tiếp tục làm mới phiên.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Kiểm tra đồng bộ với quy tắc bảo mật JWT của dự án.
