# Integration Test - Auth / Register

## Thông tin

- Feature: `auth`
- Function: `register`
- Cấp độ: Integration
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `AuthController` + routing/DI/validation/middleware/problem details (`POST /api/auth/register`)
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử HTTP pipeline cho đăng ký: binding/validation, status code, content type, response body, ProblemDetails.
- Dùng `WebApplicationFactory<Program>`; mock/fake `IAuthService` để cô lập controller/HTTP layer (theo pattern test hiện có của login/refresh).
- Không kiểm thử trực tiếp PostgreSQL/EF trong nhóm case này.

## Môi trường

- Cấu hình: `WebApplicationFactory` mặc định (Development/test host)
- Dữ liệu seed: không cần
- Cách reset dữ liệu: không cần (fake service trong DI)

## Dữ liệu mẫu

- Request hợp lệ mẫu:
```json
{
  "username": "Player",
  "email": "player@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Response token mẫu (fake `IAuthService.RegisterAsync` trả về):
```json
{
  "accessToken": "access-token",
  "refreshToken": "refresh-token",
  "tokenType": "Bearer",
  "expiresIn": 900,
  "refreshExpiresIn": 604800
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request | Kỳ vọng | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-AUTH-REG-001 | Đăng ký hợp lệ trả token | Fake `IAuthService.RegisterAsync` trả `AuthTokenResponse` mẫu | `POST /api/auth/register` body hợp lệ mẫu | HTTP 201; `Content-Type: application/json`; body có `accessToken="access-token"`, `refreshToken="refresh-token"`, `tokenType="Bearer"`, `expiresIn=900`, `refreshExpiresIn=604800` | Không lộ `password`/`passwordHash` | P1 | Planned | `AuthRegisterEndpointTests.Register_ValidRequest_ReturnsCreatedWithTokens` |
| IT-AUTH-REG-002 | Request không hợp lệ bị chặn bởi validation | Fake service có sẵn | `POST /api/auth/register` với subcase `.1` - `.4` | HTTP 400; `Content-Type: application/problem+json`; body có `code="VALIDATION_INVALID_REQUEST"`; `errors` chứa field tương ứng | `IAuthService.RegisterAsync` không được gọi; không tạo tài khoản | P1 | Planned | `AuthRegisterEndpointTests.Register_InvalidRequest_ReturnsValidationProblem` |
| IT-AUTH-REG-003 | Email trùng trả conflict problem | Fake `IAuthService.RegisterAsync` ném `ApiException.EmailAlreadyExists()` | `POST /api/auth/register` body hợp lệ mẫu | HTTP 409; `Content-Type: application/problem+json`; body có `status=409`, `code="RESOURCE_CONFLICT"`, `traceId` không rỗng | Không lộ chi tiết DB/stack trace | P1 | Planned | `AuthRegisterEndpointTests.Register_DuplicateEmail_ReturnsConflictProblem` |

## Chi tiết case

### IT-AUTH-REG-001 - Đăng ký hợp lệ trả token

- Precondition:
  - DI thay `IAuthService` bằng fake.
  - `RegisterAsync` trả `AuthTokenResponse` với `AccessToken="access-token"`, `RefreshToken="refresh-token"`, `TokenType="Bearer"`, `ExpiresIn=900`, `RefreshExpiresIn=604800`.
- Request/Input:
  - Method/URL: `POST /api/auth/register`
  - Headers: `Content-Type: application/json`
  - Body:
```json
{
  "username": "Player",
  "email": "player@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request.
  2. Đọc JSON response.
- Expected:
  - HTTP status: `201 Created`.
  - `Content-Type`: `application/json`.
  - Body:
    - `accessToken` = `"access-token"`
    - `refreshToken` = `"refresh-token"`
    - `tokenType` = `"Bearer"`
    - `expiresIn` = `900`
    - `refreshExpiresIn` = `604800`
- Side effects:
  - Response không chứa `password` hoặc `passwordHash`.
- Cleanup:
  - Không cần.

### IT-AUTH-REG-002 - Request không hợp lệ bị chặn bởi validation

- Precondition:
  - DI thay `IAuthService` bằng fake.
- Request/Input:
  - Method/URL: `POST /api/auth/register`
  - Headers: `Content-Type: application/json`
- Steps:
  1. Gửi request cho từng subcase.
  2. Đọc ProblemDetails response.
- Expected chung:
  - HTTP status: `400 Bad Request`.
  - `Content-Type`: `application/problem+json`.
  - Body có `code = "VALIDATION_INVALID_REQUEST"`.
  - Body có `errors` là mảng và chứa lỗi cho field của subcase.
- Side effects:
  - `IAuthService.RegisterAsync` không được gọi.
- Subcase:
  - `IT-AUTH-REG-002.1`
    - Input body:
```json
{
  "username": "Player",
  "email": "not-an-email",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
    - Expected: `errors` có field `email`.
  - `IT-AUTH-REG-002.2`
    - Input body:
```json
{
  "username": "Player",
  "email": "player@example.com",
  "password": "weak",
  "confirmPassword": "weak"
}
```
    - Expected: `errors` có field `password`.
  - `IT-AUTH-REG-002.3`
    - Input body:
```json
{
  "username": "Player",
  "email": "player@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Different!Passw0rd1"
}
```
    - Expected: `errors` có field `confirmPassword`.
  - `IT-AUTH-REG-002.4`
    - Input body:
```json
{}
```
    - Expected: `code="VALIDATION_INVALID_REQUEST"`; `errors` có lỗi cho các field bắt buộc (`username`, `email`, `password`, `confirmPassword`).
- Ghi chú:
  - Tên field trong `errors` cần khớp theo response thực tế của middleware/serializer (ở test login hiện có là camelCase như `email`).

### IT-AUTH-REG-003 - Email trùng trả conflict problem

- Precondition:
  - DI thay `IAuthService` bằng fake.
  - `RegisterAsync` ném `ApiException.EmailAlreadyExists()`.
- Request/Input:
  - Method/URL: `POST /api/auth/register`
  - Headers: `Content-Type: application/json`
  - Body:
```json
{
  "username": "Player",
  "email": "player@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request.
  2. Đọc ProblemDetails response.
- Expected:
  - HTTP status: `409 Conflict`.
  - `Content-Type`: `application/problem+json`.
  - Body:
    - `status` = `409`
    - `code` = `"RESOURCE_CONFLICT"`
    - `traceId` không rỗng
- Side effects:
  - Không lộ chi tiết DB/stack trace.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~AuthRegisterEndpointTests"
```

## Ghi chú

- Nhóm case này theo pattern integration hiện có của `AuthLoginEndpointTests`/`AuthRefreshEndpointTests`.
- Nếu sau này cần kiểm thử thật với PostgreSQL (unique constraint, persistence), tách case DB sang fixture Testcontainers và gắn trait `Level=Integration`.
