# System Test - Auth / Refresh Token

## Thông tin

- Feature: `auth`
- Function: `refresh-token`
- Cấp độ: System
- Loại: Functional / Security
- Đối tượng kiểm thử: `POST /api/auth/refresh` (black-box)
- Môi trường: `local` (`http://localhost:5000`)
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Xác nhận người dùng giữ phiên đăng nhập bằng `refreshToken` khi `accessToken` cần làm mới.

## Điều kiện môi trường

- Base URL: `http://localhost:5000`
- Công cụ: Swagger UI / `curl`

## Dữ liệu mẫu

```json
{
  "refreshToken": "<refresh-token-from-login>"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-AUTH-REF-001 | Lấy access token mới thành công từ refresh token hợp lệ | Đã đăng nhập lấy `refreshToken` | 1. Gọi `POST /api/auth/refresh`. 2. Dùng `accessToken` mới gọi `GET /api/save-slots/me`. | `refreshToken` hợp lệ | HTTP 200 ở `/refresh`; token mới được chấp nhận khi gọi endpoint có `[Authorize]` | <điền khi chạy> | <response> | Planned |
| ST-AUTH-REF-002 | Từ chối access token hoặc refresh token sai định dạng | API đang chạy | 1. Gửi `accessToken` vào `/api/auth/refresh`. 2. Gửi chuỗi rác. | `accessToken` / `"invalid"` | HTTP 401; `code="AUTH_INVALID_REFRESH_TOKEN"` | <điền khi chạy> | <response> | Planned |

## Chi tiết case

### ST-AUTH-REF-001 - Gia hạn phiên đăng nhập

- Steps:
  1. Đăng nhập lấy `refreshToken`.
  2. Gửi `POST /api/auth/refresh`.
- Expected:
  - HTTP 200, nhận `accessToken` hợp lệ.

## Ghi chú

- Kiểm tra không rò rỉ thông tin secret trong response lỗi.
