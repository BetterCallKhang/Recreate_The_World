# Unit Test - Auth / Login

## Thông tin

- Feature: `auth`
- Function: `login`
- Cấp độ: Unit
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `AuthService.LoginAsync`, `LoginRequest`, `BcryptPasswordHasher`
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử logic đăng nhập trong `AuthService.LoginAsync` (chuẩn hóa email, xác thực mật khẩu BCrypt, timing-safe khi không tồn tại email, chặn tài khoản khóa `IsActive=false` sau khi kiểm tra mật khẩu, cập nhật `LastLoginAt`, cấp JWT độc lập cho từng tài khoản).
- Kiểm thử validation của `LoginRequest` và `BcryptPasswordHasher`.
- Không gồm: DB thật, HTTP pipeline, mạng ngoài.

## Môi trường và giả lập

- Test framework: xUnit
- Dependency giả lập/fake: `IAuthRepository`, `IPasswordHasher`, `ITokenService`, `TimeProvider` (fixed), `ILogger<AuthService>`
- Dữ liệu cố định: `Now = 2026-12-08T10:00:00Z`

## Dữ liệu mẫu

- Request hợp lệ mẫu:
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
- Kỳ vọng mẫu khi đăng nhập thành công:
  - Email query dạng normalize (`trim` + chữ thường)
  - `user.LastLoginAt = 2026-12-08T10:00:00Z`, `SaveChangesAsync` gọi 1 lần
  - Trả về `AuthTokenResponse` với `TokenType="Bearer"`, `ExpiresIn=900`, `RefreshExpiresIn=604800`

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-AUTH-LOG-001 | Đăng nhập hợp lệ chuẩn hóa email, cập nhật LastLoginAt và trả token | `ExistingUser` active; `Verify -> true` | `Email="  PLAYER@EXAMPLE.COM "`, `Password="Str0ng!Passw0rd"` | Query `player@example.com`; cập nhật `LastLoginAt`; `SaveChangesAsync` gọi 1 lần; trả `AuthTokenResponse` Bearer | Functional | P1 | Passed | `AuthServiceTests.Login_ValidActiveUser_NormalizesEmailUpdatesLastLoginAndReturnsTokens` |
| UT-AUTH-LOG-002 | Đăng nhập đa tài khoản TK1 và TK2 trả token độc lập | 2 user active `tk1@example.com` và `tk2@example.com` | Gọi `LoginAsync` lần lượt với `tk1` và `tk2` | Mỗi tài khoản nhận token khác nhau tương ứng đúng `UserId`; không lẫn dữ liệu | Security/Functional | P1 | Passed | `AuthServiceTests.Login_DistinctAccounts_ReturnsIsolatedTokensForEachUser` |
| UT-AUTH-LOG-003 | Email không tồn tại vẫn chạy dummy BCrypt verify và ném 401 | `GetByEmailAsync -> null` | `Email="unknown@example.com"`, `Password="Str0ng!Passw0rd"` | Gọi `Verify(password, "")` (timing-safe); ném `ApiException(401, AUTH_INVALID_CREDENTIALS)`; không gọi `SaveChangesAsync` / `CreateTokens` | Security | P1 | Passed | `AuthServiceTests.Login_UnknownEmail_RunsDummyVerifyAndThrowsInvalidCredentials` |
| UT-AUTH-LOG-004 | Mật khẩu sai ném 401 và không cập nhật DB | `ExistingUser` active; `Verify -> false` | `Email="player@example.com"`, `Password="Wrong!Password"` | Ném `ApiException(401, AUTH_INVALID_CREDENTIALS)`; không lưu DB, không cấp token | Security/Functional | P1 | Passed | `AuthServiceTests.Login_WrongPassword_ThrowsInvalidCredentialsWithoutSaving` |
| UT-AUTH-LOG-005 | Tài khoản bị khóa đúng mật khẩu ném 403 | `ExistingUser.IsActive=false`; `Verify -> true` | `Email="player@example.com"`, `Password="Str0ng!Passw0rd"` | Ném `ApiException(403, AUTH_ACCOUNT_DISABLED)`; không cấp token | Security | P1 | Passed | `AuthServiceTests.Login_DisabledAccountWithCorrectPassword_ThrowsAccountDisabled` |
| UT-AUTH-LOG-006 | Tài khoản bị khóa sai mật khẩu ném 401 không lộ trạng thái khóa | `ExistingUser.IsActive=false`; `Verify -> false` | `Email="player@example.com"`, `Password="Wrong!Password"` | Ném `ApiException(401, AUTH_INVALID_CREDENTIALS)`, không trả 403 | Security | P1 | Passed | `AuthServiceTests.Login_DisabledAccountWithWrongPassword_ThrowsInvalidCredentials` |
| UT-AUTH-LOG-007 | Validation `LoginRequest` chấp nhận request hợp lệ và chặn email/password sai | `Validator.TryValidateObject(validateAllProperties=true)` | Email rỗng / sai định dạng / 256 ký tự; Password rỗng / 129 ký tự | Request hợp lệ trả danh sách lỗi rỗng; các subcase sai trả lỗi đúng field `Email`/`Password` | Functional | P1 | Passed | `LoginRequestTests` |
| UT-AUTH-LOG-008 | `BcryptPasswordHasher` hash và verify an toàn kể cả hash rỗng/hỏng | Không có | Password đúng/sai, hash rỗng `""`, hash hỏng `"not-a-valid-bcrypt-hash"` | Hash khác plaintext; đúng trả `true`; sai/rỗng/hỏng trả `false`, không ném ngoại lệ | Security | P1 | Passed | `BcryptPasswordHasherTests` |

## Chi tiết case

### UT-AUTH-LOG-001 - Đăng nhập hợp lệ chuẩn hóa email

- Precondition:
  - `FakeAuthRepository` trả về `User` có `IsActive=true`, `PasswordHash="stored-hash"`.
  - `FakePasswordHasher.Verify` trả `true`.
- Input:
  - `Email: "  PLAYER@EXAMPLE.COM "`
  - `Password: "Str0ng!Passw0rd"`
- Steps:
  1. Gọi `AuthService.LoginAsync(request, CancellationToken.None)`.
- Expected:
  - Query email `player@example.com`, `LastLoginAt == Now.UtcDateTime`, `SaveChangesCallCount == 1`, trả `AuthTokenResponse`.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&(FullyQualifiedName~Login|FullyQualifiedName~BcryptPasswordHasher)"
```

## Ghi chú

- Không mock `DbContext`; chỉ dùng fake interface.
