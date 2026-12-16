# System Test - Auth / Login

## Thông tin

- Feature: `auth`
- Function: `login`
- Cấp độ: System
- Loại: Functional / Security
- Đối tượng kiểm thử: API `POST /api/auth/login` đang chạy thật (black-box)
- Môi trường: `local` (`http://localhost:5000` + PostgreSQL dev)
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-system-test.md`

## Phạm vi

- Xác nhận luồng đăng nhập đa tài khoản end-to-end qua HTTP thật (Swagger / curl / Unity client).
- Ngoài phạm vi: Load/stress test.

## Điều kiện môi trường

- Base URL: `http://localhost:5000`
- Tài khoản test: TK1 (`tk1@example.com`), TK2 (`tk2@example.com`), TK_Disabled (`is_active=false`)
- Công cụ: Swagger UI / `curl` / Unity PlayMode

## Dữ liệu mẫu

```json
{
  "email": "tk1@example.com",
  "password": "Str0ng!Passw0rd"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-AUTH-LOG-001 | Đăng nhập TK1 và TK2 nhận đúng token tách biệt | API và DB dev đang chạy; đã có TK1 và TK2 | 1. Gửi `POST /api/auth/login` cho TK1. 2. Gửi `POST /api/auth/login` cho TK2. | TK1 & TK2 hợp lệ | HTTP 200 cho cả 2; `accessToken` và `refreshToken` khác nhau; không trả `passwordHash` | <điền khi chạy> | <response/log> | Planned |
| ST-AUTH-LOG-002 | Sai mật khẩu hoặc email chưa đăng ký trả 401 | API đang chạy | 1. Gửi sai password cho TK1. 2. Gửi email chưa tồn tại. | `Wrong!Passw0rd` / `nobody@example.com` | HTTP 401; `code="AUTH_INVALID_CREDENTIALS"`; thông báo chung không lộ email tồn tại | <điền khi chạy> | <response/log> | Planned |
| ST-AUTH-LOG-003 | Tài khoản bị vô hiệu hóa trả 403 | Có tài khoản `is_active=false` | 1. Gửi `POST /api/auth/login` đúng mật khẩu. | TK_Disabled + mật khẩu đúng | HTTP 403; `code="AUTH_ACCOUNT_DISABLED"` | <điền khi chạy> | <response/log> | Planned |

## Chi tiết case

### ST-AUTH-LOG-001 - Đăng nhập TK1 và TK2

- Precondition:
  - Đã chạy `docker compose -f docker-compose.dev.yml up -d`, `npm run db:migrate`, `npm run dotnet:run`.
- Steps:
  1. Gọi `POST http://localhost:5000/api/auth/login` với TK1.
  2. Gọi `POST http://localhost:5000/api/auth/login` với TK2.
- Expected:
  - HTTP 200; JSON chứa `accessToken`, `refreshToken`, `tokenType="Bearer"`, `expiresIn=900`, `refreshExpiresIn=604800`.

## Ghi chú

- System test là black-box; kiểm tra trực tiếp qua HTTP response và dữ liệu trả về.
