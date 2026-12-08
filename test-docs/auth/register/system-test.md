# System Test - Auth / Register

## Thông tin

- Feature: `auth`
- Function: `register`
- Cấp độ: System
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: API đã deploy (black-box)
- Môi trường: `local/staging` (cần API chạy thật + DB thật đã migrate)
- Tài liệu liên quan: `docs/testing.md`, `test-docs/template-system-test.md`

## Phạm vi

- Xác nhận hành vi đăng ký tài khoản qua HTTP API thật.
- Bao gồm: đăng ký hợp lệ, từ chối dữ liệu không hợp lệ, từ chối email trùng, tài khoản mới đăng nhập được.
- Ngoài phạm vi: UI client, performance/load, kiểm thử production.

## Điều kiện môi trường

- Base URL: `http://localhost:5000` (hoặc URL môi trường test)
- Endpoint: `POST /api/auth/register`
- Version/commit/build: `<git sha / tag>`
- Dữ liệu test: dùng email duy nhất theo timestamp để tránh đụng dữ liệu cũ
- Công cụ: `curl` / Postman

## Dữ liệu mẫu

- Request hợp lệ mẫu:
```json
{
  "username": "Player",
  "email": "player+<timestamp>@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test | Kỳ vọng | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-AUTH-REG-001 | Đăng ký tài khoản mới hợp lệ | API đang chạy; DB kết nối bình thường; email chưa tồn tại | 1. Gửi `POST /api/auth/register` với body hợp lệ. 2. Quan sát status/body. | Email mới `player+<timestamp>@example.com`, username/password/confirmPassword hợp lệ | HTTP 201; body JSON có `accessToken`, `refreshToken`, `tokenType="Bearer"`, `expiresIn`, `refreshExpiresIn`; không trả về password/hash | <điền khi chạy> | <response/log/request-id> | Planned |
| ST-AUTH-REG-002 | Từ chối email đã đăng ký | Đã có tài khoản với email test (từ ST-AUTH-REG-001 hoặc seed) | 1. Gửi lại `POST /api/auth/register` với cùng email. | Email đã tồn tại, dữ liệu còn lại hợp lệ | HTTP 409; `application/problem+json`; body có `code="RESOURCE_CONFLICT"` (hoặc mã conflict tương đương theo contract), có `status=409` | <điền khi chạy> | <response/log> | Planned |
| ST-AUTH-REG-003 | Từ chối request không hợp lệ | API đang chạy | 1. Gửi request cho từng subcase. 2. Quan sát status/body. | Xem subcase `.1` - `.4` | HTTP 400; `application/problem+json`; body có `code="VALIDATION_INVALID_REQUEST"`; có lỗi field tương ứng | <điền khi chạy> | <response/log> | Planned |
| ST-AUTH-REG-004 | Tài khoản vừa đăng ký có thể đăng nhập | ST-AUTH-REG-001 đã pass | 1. Gọi `POST /api/auth/login` với email/password vừa đăng ký. | Cùng email/password của ST-AUTH-REG-001 | HTTP 200; body JSON có `accessToken`, `refreshToken`, `tokenType="Bearer"` | <điền khi chạy> | <response/log> | Planned |

## Chi tiết case

### ST-AUTH-REG-001 - Đăng ký tài khoản mới hợp lệ

- Precondition:
  - API và DB test đang chạy.
  - Email test chưa tồn tại.
- Input:
  - Method/URL: `POST {BaseUrl}/api/auth/register`
  - Body:
```json
{
  "username": "Player",
  "email": "player+20261208@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request.
  2. Kiểm tra status code, content type, body.
- Expected:
  - HTTP status: `201`.
  - Body có `accessToken` (chuỗi không rỗng).
  - Body có `refreshToken` (chuỗi không rỗng).
  - Body có `tokenType` = `"Bearer"`.
  - Body có `expiresIn` > 0.
  - Body có `refreshExpiresIn` > 0.
  - Body không chứa `password` hoặc `passwordHash`.
- Actual:
  - <điền khi chạy>
- Evidence:
  - Response body / request ID / log.

### ST-AUTH-REG-002 - Từ chối email đã đăng ký

- Precondition:
  - Email `player+20261208@example.com` đã được đăng ký thành công.
- Input:
  - Method/URL: `POST {BaseUrl}/api/auth/register`
  - Body:
```json
{
  "username": "PlayerTwo",
  "email": "player+20261208@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request đăng ký lại với cùng email.
- Expected:
  - HTTP status: `409`.
  - `Content-Type`: `application/problem+json`.
  - Body có `status` = `409`.
  - Body có `code` = `"RESOURCE_CONFLICT"`.
  - Không tạo thêm tài khoản mới cho email đó.
- Actual:
  - <điền khi chạy>
- Evidence:
  - Response body / log.

### ST-AUTH-REG-003 - Từ chối request không hợp lệ

- Precondition:
  - API đang chạy.
- Steps:
  1. Gửi từng subcase.
  2. Kiểm tra response.
- Expected chung:
  - HTTP status: `400`.
  - `Content-Type`: `application/problem+json`.
  - Body có `code` = `"VALIDATION_INVALID_REQUEST"`.
- Subcase:
  - `ST-AUTH-REG-003.1`
    - Input:
```json
{
  "username": "Player",
  "email": "not-an-email",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Str0ng!Passw0rd"
}
```
    - Expected: lỗi validation cho field `email`.
  - `ST-AUTH-REG-003.2`
    - Input:
```json
{
  "username": "Player",
  "email": "player+badpass@example.com",
  "password": "weak",
  "confirmPassword": "weak"
}
```
    - Expected: lỗi validation cho field `password`.
  - `ST-AUTH-REG-003.3`
    - Input:
```json
{
  "username": "Player",
  "email": "player+mismatch@example.com",
  "password": "Str0ng!Passw0rd",
  "confirmPassword": "Different!Passw0rd1"
}
```
    - Expected: lỗi validation cho field `confirmPassword`.
  - `ST-AUTH-REG-003.4`
    - Input:
```json
{}
```
    - Expected: lỗi validation cho các field bắt buộc.
- Actual:
  - <điền khi chạy>
- Evidence:
  - Response body / log.

### ST-AUTH-REG-004 - Tài khoản vừa đăng ký có thể đăng nhập

- Precondition:
  - ST-AUTH-REG-001 đã pass.
  - Có email/password đã đăng ký thành công.
- Input:
  - Method/URL: `POST {BaseUrl}/api/auth/login`
  - Body:
```json
{
  "email": "player+20261208@example.com",
  "password": "Str0ng!Passw0rd"
}
```
- Steps:
  1. Gửi request login với đúng credential vừa đăng ký.
- Expected:
  - HTTP status: `200`.
  - Body có `accessToken` (chuỗi không rỗng).
  - Body có `refreshToken` (chuỗi không rỗng).
  - Body có `tokenType` = `"Bearer"`.
- Actual:
  - <điền khi chạy>
- Evidence:
  - Response body / log.

## Ghi chú

- Chạy sau khi có môi trường API + DB đã migrate.
- Không dùng dữ liệu production.
- Nên dùng email duy nhất cho mỗi lần chạy để tránh phụ thuộc dữ liệu cũ.
