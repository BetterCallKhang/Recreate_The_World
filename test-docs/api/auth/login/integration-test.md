# Integration Test - Auth / Login

## Thông tin

- Feature: `auth`
- Function: `login`
- Cấp độ: Integration
- Loại: Functional / Security
- Đối tượng kiểm thử: `POST /api/auth/login` + `AuthController` + `AuthService` + `JwtTokenService` + PostgreSQL
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử HTTP pipeline thực tế của `POST /api/auth/login` với `WebApplicationFactory<Program>` và PostgreSQL thật qua `Testcontainers.PostgreSql` (đã chạy Flyway migrations).

## Môi trường

- Cấu hình: `WebApplicationFactory<Program>` ghi đè `AppDbContext` trỏ tới container `postgres:16-alpine`.
- Dữ liệu seed: Tạo mới user qua `/api/auth/register` hoặc chèn trực tiếp vào `AppDbContext` với email duy nhất theo GUID.
- Cách reset dữ liệu: Container riêng cho fixture, mỗi case dùng email độc lập.

## Dữ liệu mẫu

- Request hợp lệ mẫu:
```json
{
  "email": "tk1@example.com",
  "password": "Str0ng!Passw0rd"
}
```
- Response mẫu (`200 OK`):
```json
{
  "accessToken": "<jwt>",
  "refreshToken": "<jwt>",
  "tokenType": "Bearer",
  "expiresIn": 900,
  "refreshExpiresIn": 604800
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-AUTH-LOG-001 | Đăng nhập đa tài khoản TK1 và TK2 trả claims JWT tách biệt | Đã đăng ký TK1 và TK2 trong PostgreSQL | `POST /api/auth/login` với email viết hoa/có khoảng trắng cho TK1, sau đó TK2 | HTTP 200; JWT `sub` và `email` khác nhau đúng từng tài khoản; không lộ `passwordHash` | Cả 2 dòng trong bảng `users` có `last_login_at != null` | P1 | Passed | `AuthLoginAndRefreshEndpointTests.Login_MultiAccountTk1AndTk2_ReturnsIsolatedClaimsAndUpdatesLastLogin` |
| IT-AUTH-LOG-002 | Email không tồn tại hoặc sai mật khẩu trả 401 ProblemDetails | Có 1 tài khoản active | `POST /api/auth/login` với email lạ hoặc mật khẩu sai | HTTP 401; `application/problem+json`; `code="AUTH_INVALID_CREDENTIALS"` | Không cập nhật `last_login_at` | P1 | Passed | `AuthLoginAndRefreshEndpointTests.Login_UnknownEmailAndWrongPassword_ReturnUnauthorizedProblem` |
| IT-AUTH-LOG-003 | Tài khoản `IsActive=false` trả 403 ProblemDetails | Có user `IsActive=false` với hash BCrypt hợp lệ | `POST /api/auth/login` đúng mật khẩu | HTTP 403; `application/problem+json`; `code="AUTH_ACCOUNT_DISABLED"` | Không cấp token | P1 | Passed | `AuthLoginAndRefreshEndpointTests.Login_DisabledAccount_ReturnsForbiddenProblem` |

## Chi tiết case

### IT-AUTH-LOG-001 - Đăng nhập đa tài khoản TK1 và TK2

- Precondition:
  - Docker đang chạy; container PostgreSQL đã migrate `V1..V4`.
- Request/Input:
  - Method/URL: `POST /api/auth/login`
  - Body: `{"email": "  TK1@example.com ", "password": "Str0ng!Passw0rd"}` và `{"email": "tk2@example.com", "password": "Str0ng!Passw0rd"}`
- Steps:
  1. Gửi request đăng nhập lần lượt cho TK1 và TK2.
  2. Giải mã JWT và đọc bảng `users` từ PostgreSQL.
- Expected:
  - HTTP status: `200 OK`, `Content-Type: application/json`
  - Claims `sub` và `email` khớp đúng từng user; `last_login_at` được ghi nhận.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~AuthLoginAndRefreshEndpointTests"
```

## Ghi chú

- Yêu cầu Docker Desktop đang chạy để Testcontainers khởi tạo PostgreSQL.
