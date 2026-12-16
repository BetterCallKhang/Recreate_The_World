# Integration Test - Auth / Refresh Token

## Thông tin

- Feature: `auth`
- Function: `refresh-token`
- Cấp độ: Integration
- Loại: Functional / Security
- Đối tượng kiểm thử: `POST /api/auth/refresh` + `JwtTokenService` + PostgreSQL
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử HTTP pipeline thực tế của `POST /api/auth/refresh` với `WebApplicationFactory<Program>` và `PostgresFixture`.

## Môi trường

- Container `postgres:16-alpine` với migration `V1..V4`.

## Dữ liệu mẫu

```json
{
  "refreshToken": "<valid-refresh-jwt>"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-AUTH-REF-001 | Refresh token hợp lệ trả AccessToken mới | Đã đăng ký user và lấy `refreshToken` | `POST /api/auth/refresh` với `refreshToken` hợp lệ | HTTP 200; JSON có `accessToken` mới và `expiresIn > 0` | Token mới dùng được cho endpoint yêu cầu Bearer | P1 | Passed | `AuthLoginAndRefreshEndpointTests.Refresh_ValidRefreshToken_ReturnsNewAccessToken` |
| IT-AUTH-REF-002 | Gửi AccessToken hoặc chuỗi sai bị từ chối 401 | Đã đăng ký user và lấy `accessToken` | `POST /api/auth/refresh` với `accessToken` hoặc `"not-a-valid-jwt"` | HTTP 401; `application/problem+json`; `code="AUTH_INVALID_REFRESH_TOKEN"` | Không cấp token mới | P1 | Passed | `AuthLoginAndRefreshEndpointTests.Refresh_AccessTokenOrInvalidToken_ReturnsUnauthorizedProblem` |

## Chi tiết case

### IT-AUTH-REF-001 - Làm mới access token

- Steps:
  1. Gọi `POST /api/auth/register` lấy `refreshToken`.
  2. Gọi `POST /api/auth/refresh` với `refreshToken`.
- Expected:
  - HTTP `200 OK`, trả về `accessToken` không rỗng.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~AuthLoginAndRefreshEndpointTests"
```

## Ghi chú

- Yêu cầu Docker Desktop đang chạy.
