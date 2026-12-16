# Unit Test - Auth / Refresh Token

## Thông tin

- Feature: `auth`
- Function: `refresh-token`
- Cấp độ: Unit
- Loại: Functional / Security
- Đối tượng kiểm thử: `AuthService.RefreshAsync`, `JwtTokenService.ValidateRefreshToken`, `JwtTokenService.CreateRefreshedTokens`, `RefreshTokenRequest`
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử cấp mới access token, quy tắc rotate refresh token khi thời hạn còn lại `<= 6 ngày` và giữ nguyên (`null`) khi `> 6 ngày`.
- Kiểm thử xác thực refresh JWT (`ClockSkew = TimeSpan.Zero`, chặn `token_type="access"`, sai chữ ký/issuer, `sub` không phải GUID, chuỗi rỗng/hỏng).
- Kiểm thử từ chối user đã xóa (401) hoặc bị khóa (403).

## Môi trường và giả lập

- Test framework: xUnit
- Dependency giả lập/fake: `IAuthRepository`, `ITokenService`, `TimeProvider` (fixed), `Options.Create(JwtOptions)`

## Dữ liệu mẫu

- `JwtOptions`: `AccessTokenLifetime=15` phút, `RefreshTokenLifetime=7` ngày, `RefreshTokenRotationThresholdDays=6` ngày.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-AUTH-REF-001 | Refresh token hợp lệ còn > 6 ngày chỉ cấp AccessToken mới | User active; `ExpiresAt = Now + 6d 1h` | `RefreshToken="valid-refresh-token"` | Trả `AccessToken` mới, `ExpiresIn=900`, `RefreshToken=null` | Functional | P1 | Passed | `AuthServiceTests.Refresh_ValidTokenAboveRotationThreshold_ReturnsAccessTokenOnly` |
| UT-AUTH-REF-002 | Refresh token hợp lệ còn <= 6 ngày rotate cả RefreshToken mới | User active; `ExpiresAt = Now + 2d` (hoặc đúng `6d`) | `RefreshToken="near-expiry-refresh-token"` | Trả cả `AccessToken` mới và `RefreshToken` mới (`RefreshExpiresIn=604800`) | Functional | P1 | Passed | `AuthServiceTests.Refresh_ValidTokenWithinRotationThreshold_ReturnsRotatedRefreshToken` |
| UT-AUTH-REF-003 | Token không hợp lệ ném 401 | `ValidateRefreshToken -> null` | `RefreshToken="invalid-token"` | Ném `ApiException(401, AUTH_INVALID_REFRESH_TOKEN)`; không gọi `CreateRefreshedTokens` | Security | P1 | Passed | `AuthServiceTests.Refresh_InvalidToken_ThrowsInvalidRefreshToken` |
| UT-AUTH-REF-004 | User đã bị xóa ném 401 không lộ trạng thái | `ValidateRefreshToken` hợp lệ; `GetByIdAsync -> null` | `RefreshToken="valid-token-deleted-user"` | Ném `ApiException(401, AUTH_INVALID_REFRESH_TOKEN)` | Security | P1 | Passed | `AuthServiceTests.Refresh_DeletedUser_ThrowsInvalidRefreshToken` |
| UT-AUTH-REF-005 | User bị vô hiệu hóa ném 403 | `GetByIdAsync` trả user `IsActive=false` | `RefreshToken="valid-token-disabled-user"` | Ném `ApiException(403, AUTH_ACCOUNT_DISABLED)` | Security | P1 | Passed | `AuthServiceTests.Refresh_DisabledUser_ThrowsAccountDisabled` |
| UT-AUTH-REF-006 | `JwtTokenService.ValidateRefreshToken` phân biệt user, kiểm tra `ClockSkew=0`, chặn access token / sai key / sub hỏng | `JwtTokenService` cấu hình HS256 hợp lệ | Token hợp lệ TK1/TK2, sắp hết hạn, hết hạn 1s, rỗng, malformed, access token, sai key/issuer, `sub="abc-not-a-guid"` | Token hợp lệ trả `RefreshTokenContext` đúng `UserId`; tất cả case sai trả `null` không ném ngoại lệ | Security | P1 | Passed | `JwtTokenServiceTests` |
| UT-AUTH-REF-007 | `JwtTokenService.CreateRefreshedTokens` kiểm tra biên ngưỡng 6 ngày | `RefreshTokenRotationThresholdDays=6` | Còn `6d + 1s` vs `6d` vs `2d` | `> 6d`: `RefreshToken=null`; `<= 6d`: cấp `RefreshToken` mới | Functional | P1 | Passed | `JwtTokenServiceTests.CreateRefreshedTokens_*` |
| UT-AUTH-REF-008 | Validation `RefreshTokenRequest` chặn token rỗng và > 4096 ký tự | `Validator.TryValidateObject` | `""` và chuỗi 4097 ký tự | Trả lỗi validation trên field `RefreshToken` | Functional | P1 | Passed | `RefreshTokenRequestTests` |

## Chi tiết case

### UT-AUTH-REF-006 - Xác thực refresh JWT bằng `JwtTokenService`

- Steps:
  1. Gọi `JwtTokenService.ValidateRefreshToken(...)` với từng nhóm input hợp lệ, biên và bất thường.
- Expected:
  - Chỉ refresh token còn hạn, đúng key/issuer/audience, `token_type="refresh"` và `sub` là GUID hợp lệ mới trả `RefreshTokenContext`.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&(FullyQualifiedName~Refresh|FullyQualifiedName~JwtTokenService)"
```

## Ghi chú

- `JwtTokenService` thiết lập `ClockSkew = TimeSpan.Zero` theo đúng API contract.
