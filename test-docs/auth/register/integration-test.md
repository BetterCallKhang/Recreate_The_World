# Integration Test - Auth / Register

## Thông tin

- Feature: `auth`
- Function: `register`
- Cấp độ: Integration
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `AuthController` + DI + validation/middleware/problem details + `AuthService` + `AuthRepository` + EF (`POST /api/auth/register`)
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử end-to-end API register qua HTTP pipeline thật với PostgreSQL thật (Testcontainers).
- Bao gồm: routing/binding/validation, status code, content type, response body, ProblemDetails, lưu dữ liệu user, xung đột email ở DB.
- Không fake `IAuthService`; dùng service/repository thật với DB test.

## Môi trường

- Cấu hình: `WebApplicationFactory<Program>` override `DbContextOptions<AppDbContext>` sang connection string của Testcontainers.
- Dữ liệu seed: tạo trực tiếp trong Arrange của từng case (DB test trống ban đầu theo fixture).
- Cách reset dữ liệu: dùng email duy nhất cho case thành công; case cần dữ liệu sẵn thì insert đúng dữ liệu tối thiểu của case đó.

## Dữ liệu mẫu

- Request hợp lệ mẫu:
```json
{
  "username": "Player",
  "email": "player-<unique>@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-AUTH-REG-001 | Đăng ký hợp lệ trả token và lưu user | PostgreSQL test container đang chạy; migration đã áp dụng | `POST /api/auth/register` body hợp lệ với email duy nhất | HTTP 201; `Content-Type: application/json`; body có `accessToken`, `refreshToken` không rỗng, `tokenType="Bearer"`, `expiresIn>0`, `refreshExpiresIn>0` | DB có user với email normalize; `PasswordHash` không phải plaintext; không trả `passwordHash` | P1 | Passed | `AuthRegisterEndpointTests.Register_ValidRequest_ReturnsCreatedWithTokens` |
| IT-AUTH-REG-002 | Request không hợp lệ bị chặn bởi validation | PostgreSQL test container đang chạy | `POST /api/auth/register` với subcase `.1` - `.4` | HTTP 400; `Content-Type: application/problem+json`; body có `code="VALIDATION_INVALID_REQUEST"`; `errors` chứa field tương ứng | Request bị chặn ở validation; không tạo dữ liệu mới | P1 | Passed | `AuthRegisterEndpointTests.Register_InvalidRequest_ReturnsValidationProblem` |
| IT-AUTH-REG-003 | Email trùng trả conflict problem | DB đã có user với email trùng | `POST /api/auth/register` body hợp lệ với email đã tồn tại | HTTP 409; `Content-Type: application/problem+json`; body có `status=409`, `code="RESOURCE_CONFLICT"`, `traceId` không rỗng | Không lộ chi tiết DB/stack trace; không tạo thêm tài khoản trùng | P1 | Passed | `AuthRegisterEndpointTests.Register_DuplicateEmail_ReturnsConflictProblem` |

## Chi tiết case

### IT-AUTH-REG-001 - Đăng ký hợp lệ trả token và lưu user

- Precondition:
  - `PostgresFixture` đã chạy container và áp migration `V*.sql`.
  - Email dùng cho test chưa tồn tại.
- Request/Input:
  - Method/URL: `POST /api/auth/register`
  - Headers: `Content-Type: application/json`
  - Body:
```json
{
  "username": "Player",
  "email": "player-<unique>@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request.
  2. Đọc JSON response.
  3. Truy vấn DB theo email normalize.
- Expected:
  - HTTP status: `201 Created`.
  - `Content-Type`: `application/json`.
  - Body:
    - `accessToken` không rỗng.
    - `refreshToken` không rỗng.
    - `tokenType` = `"Bearer"`.
    - `expiresIn` > `0`.
    - `refreshExpiresIn` > `0`.
- Side effects:
  - DB có 1 user với email normalize của request.
  - `Username = "Player"`.
  - `IsActive = true`.
  - `PasswordHash` khác plaintext `"Str0ng!Passw0rd"`.
  - Response không chứa `passwordHash`.
- Cleanup:
  - Không cần (dùng email duy nhất).

### IT-AUTH-REG-002 - Request không hợp lệ bị chặn bởi validation

- Precondition:
  - `PostgresFixture` đã chạy container.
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
  - Request bị chặn ở validation pipeline.
  - Không tạo dữ liệu mới từ request không hợp lệ.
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
  - Tên field trong `errors` cần khớp theo response thực tế của middleware/serializer (camelCase).

### IT-AUTH-REG-003 - Email trùng trả conflict problem

- Precondition:
  - DB đã có user với email trùng (insert trực tiếp trong Arrange).
- Request/Input:
  - Method/URL: `POST /api/auth/register`
  - Headers: `Content-Type: application/json`
  - Body:
```json
{
  "username": "Player",
  "email": "duplicate-<unique>@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Insert user có sẵn với cùng email.
  2. Gửi request đăng ký với email đó.
  3. Đọc ProblemDetails response.
- Expected:
  - HTTP status: `409 Conflict`.
  - `Content-Type`: `application/problem+json`.
  - Body:
    - `status` = `409`
    - `code` = `"RESOURCE_CONFLICT"`
    - `traceId` không rỗng
- Side effects:
  - Không lộ chi tiết DB/stack trace.
  - Không tạo thêm tài khoản trùng.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~AuthRegisterEndpointTests"
```

## Ghi chú

- Test này cần Docker để chạy Testcontainers PostgreSQL.
- Dùng email duy nhất cho case thành công để tránh phụ thuộc dữ liệu còn lại.
