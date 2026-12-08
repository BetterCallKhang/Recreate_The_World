# Unit Test - Auth / Register

## Thông tin

- Feature: `auth`
- Function: `register`
- Cấp độ: Unit
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `AuthService.RegisterAsync`, `RegisterRequest` (DataAnnotations)
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử logic nghiệp vụ đăng ký trong `AuthService` (normalize email, kiểm tra trùng email, tạo user, hash mật khẩu, xử lý race condition unique DB, cấp token).
- Kiểm thử validation của `RegisterRequest`.
- Không gồm: DB thật, HTTP pipeline, filesystem, mạng ngoài.

## Môi trường và giả lập

- Test framework: xUnit
- Dependency giả lập/fake: `IAuthRepository`, `IPasswordHasher`, `ITokenService`, `TimeProvider` (fixed), `ILogger<AuthService>`
- Dữ liệu cố định: `Now = 2026-12-08T10:00:00Z` (`DateTimeOffset`)

## Dữ liệu mẫu

- Request hợp lệ mẫu:
  - `Username`: `Player`
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Kỳ vọng mẫu khi đăng ký thành công:
  - Email lưu/query dạng normalize: `player@example.com`
  - `IsActive = true`
  - `CreatedAt = 2026-12-08T10:00:00Z`
  - `PasswordHash` là kết quả từ `IPasswordHasher.Hash("Str0ng!Passw0rd")`

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-AUTH-REG-001 | Đăng ký hợp lệ tạo user và trả token | `GetByEmailAsync("player@example.com") -> null`; `Hash("Str0ng!Passw0rd") -> "hashed-password"`; `CreateTokens(...)` trả `AuthTokenResponse { AccessToken="access-token", RefreshToken="refresh-token", TokenType="Bearer", ExpiresIn=900, RefreshExpiresIn=604800 }`; `TimeProvider` trả `2026-12-08T10:00:00Z` | `Username="Player"`, `Email="  PLAYER@example.com "`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd"` | Query email `player@example.com`; `Add` user với `Id!=Guid.Empty`, `Username="Player"`, `Email="player@example.com"`, `PasswordHash="hashed-password"`, `IsActive=true`, `CreatedAt=2026-12-08T10:00:00Z`; `SaveChangesAsync` gọi 1 lần; `CreateTokens(user, 2026-12-08T10:00:00Z)` được gọi; trả về đúng `AuthTokenResponse` với `AccessToken="access-token"`, `RefreshToken="refresh-token"`, `TokenType="Bearer"`, `ExpiresIn=900`, `RefreshExpiresIn=604800` | Functional | P1 | Planned | `AuthServiceTests.Register_ValidRequest_NormalizesEmailCreatesUserAndReturnsTokens` |
| UT-AUTH-REG-002 | Từ chối đăng ký khi email đã tồn tại | `GetByEmailAsync("player@example.com") -> User` đã tồn tại | `Username="Player"`, `Email="  PLAYER@example.com "`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd"` | Ném `ApiException` `StatusCode=409`, `Code="RESOURCE_CONFLICT"`; không gọi `Add`; không gọi `SaveChangesAsync`; không gọi `CreateTokens` | Functional | P1 | Planned | `AuthServiceTests.Register_EmailAlreadyExists_ThrowsEmailAlreadyExists` |
| UT-AUTH-REG-003 | Race condition unique email được map thành conflict | `GetByEmailAsync("player@example.com") -> null`; `SaveChangesAsync` ném `DbUpdateException` với inner `PostgresException(SqlState="23505")` | `Username="Player"`, `Email="player@example.com"`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd"` | Ném `ApiException` `StatusCode=409`, `Code="RESOURCE_CONFLICT"` | Functional/Regression | P1 | Planned | `AuthServiceTests.Register_SaveChangesUniqueViolation_ThrowsEmailAlreadyExists` |
| UT-AUTH-REG-004 | Lỗi DB không phải unique violation không bị nuốt | `GetByEmailAsync("player@example.com") -> null`; `SaveChangesAsync` ném `DbUpdateException("db error", new InvalidOperationException("other db error"))` | `Username="Player"`, `Email="player@example.com"`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd"` | Ném lại đúng `DbUpdateException` gốc; không bị map sang `ApiException` | Regression | P1 | Planned | `AuthServiceTests.Register_SaveChangesNonUniqueDbUpdateException_Rethrows` |
| UT-AUTH-REG-005 | Request hợp lệ vượt qua validation | Không có | `Username="Player"`, `Email="player@example.com"`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd"` | Không có lỗi validation | Functional | P1 | Planned | `RegisterRequestTests.Validate_ValidRequest_ReturnsNoErrors` |
| UT-AUTH-REG-006 | Username không hợp lệ bị từ chối | Không có; các field khác dùng dữ liệu mẫu hợp lệ | Xem subcase `.1` - `.5` | Mỗi subcase có lỗi validation (xem chi tiết) | Functional | P1 | Planned | `RegisterRequestTests.Validate_InvalidUsername_ReturnsError` |
| UT-AUTH-REG-007 | Email không hợp lệ bị từ chối | Không có; các field khác dùng dữ liệu mẫu hợp lệ | Xem subcase `.1` - `.3` | Mỗi subcase có lỗi validation (xem chi tiết) | Functional | P1 | Planned | `RegisterRequestTests.Validate_InvalidEmail_ReturnsError` |
| UT-AUTH-REG-008 | Password không hợp lệ bị từ chối | Không có; các field khác dùng dữ liệu mẫu hợp lệ | Xem subcase `.1` - `.6` | Mỗi subcase có lỗi validation (xem chi tiết) | Security/Functional | P1 | Planned | `RegisterRequestTests.Validate_InvalidPassword_ReturnsError` |
| UT-AUTH-REG-009 | ConfirmPassword không khớp bị từ chối | Không có | `Username="Player"`, `Email="player@example.com"`, `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Str0ng!Passw0rd2"` | Có lỗi validation; lỗi liên quan đến `ConfirmPassword` | Functional | P1 | Planned | `RegisterRequestTests.Validate_ConfirmPasswordMismatch_ReturnsError` |

## Chi tiết case

### UT-AUTH-REG-001 - Đăng ký hợp lệ tạo user và trả token

- Precondition:
  - `FakeAuthRepository.GetByEmailAsync("player@example.com")` trả về `null`.
  - `FakePasswordHasher.Hash("Str0ng!Passw0rd")` trả về `"hashed-password"`.
  - `FakeTokenService.CreateTokens(...)` trả về `AuthTokenResponse`:
    - `AccessToken="access-token"`
    - `RefreshToken="refresh-token"`
    - `TokenType="Bearer"`
    - `ExpiresIn=900`
    - `RefreshExpiresIn=604800`
  - `TimeProvider` trả về `2026-12-08T10:00:00Z`.
- Input:
  - `Username`: `Player`
  - `Email`: `  PLAYER@example.com ` (có khoảng trắng và chữ hoa)
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Gọi `RegisterAsync(request, CancellationToken.None)`.
- Expected:
  - `GetByEmailAsync` nhận email `player@example.com`.
  - `Hash` nhận password `Str0ng!Passw0rd`.
  - User được `Add` với: `Id != Guid.Empty`, `Username="Player"`, `Email="player@example.com"`, `PasswordHash="hashed-password"`, `IsActive=true`, `CreatedAt=2026-12-08T10:00:00Z`.
  - `SaveChangesAsync` được gọi 1 lần.
  - `CreateTokens` được gọi với user vừa tạo và `issuedAt=2026-12-08T10:00:00Z`.
  - Giá trị trả về là `AuthTokenResponse` với:
    - `AccessToken="access-token"`
    - `RefreshToken="refresh-token"`
    - `TokenType="Bearer"`
    - `ExpiresIn=900`
    - `RefreshExpiresIn=604800`

### UT-AUTH-REG-002 - Từ chối đăng ký khi email đã tồn tại

- Precondition:
  - `FakeAuthRepository.GetByEmailAsync("player@example.com")` trả về một `User` đã tồn tại.
- Input:
  - `Username`: `Player`
  - `Email`: `  PLAYER@example.com `
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Gọi `RegisterAsync(request, CancellationToken.None)`.
- Expected:
  - Ném `ApiException`.
  - `StatusCode = 409`.
  - `Code = "RESOURCE_CONFLICT"`.
  - Không gọi `Add`.
  - Không gọi `SaveChangesAsync`.
  - Không gọi `CreateTokens`.

### UT-AUTH-REG-003 - Race condition unique email được map thành conflict

- Precondition:
  - `FakeAuthRepository.GetByEmailAsync("player@example.com")` trả về `null`.
  - `SaveChangesAsync` ném `DbUpdateException` với inner là `PostgresException` có `SqlState = "23505"`.
- Input:
  - `Username`: `Player`
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Gọi `RegisterAsync(request, CancellationToken.None)`.
- Expected:
  - Ném `ApiException`.
  - `StatusCode = 409`.
  - `Code = "RESOURCE_CONFLICT"`.
- Ghi chú:
  - Dựng `PostgresException` với `SqlState = PostgresErrorCodes.UniqueViolation` (`23505`) theo cách phù hợp Npgsql 8.0.x (dùng constructor/public API của phiên bản đang dùng; nếu không dựng trực tiếp được thì dùng helper/factory trong test).

### UT-AUTH-REG-004 - Lỗi DB không phải unique violation không bị nuốt

- Precondition:
  - `FakeAuthRepository.GetByEmailAsync("player@example.com")` trả về `null`.
  - `SaveChangesAsync` ném `DbUpdateException("db error", new InvalidOperationException("other db error"))`.
- Input:
  - `Username`: `Player`
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Gọi `RegisterAsync(request, CancellationToken.None)`.
- Expected:
  - Ném lại đúng `DbUpdateException` gốc.
  - Không ném `ApiException`.

### UT-AUTH-REG-005 - Request hợp lệ vượt qua validation

- Precondition:
  - Không có.
- Input:
  - `Username`: `Player`
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Gọi `Validator.TryValidateObject(request, context, results, true)`.
- Expected:
  - `results` rỗng.

### UT-AUTH-REG-006 - Username không hợp lệ bị từ chối

- Precondition:
  - Không có.
  - Các field khác dùng dữ liệu mẫu hợp lệ.
- Steps:
  1. Validate request cho từng subcase.
- Subcase:
  - `UT-AUTH-REG-006.1`
    - Input: `Username=""`
    - Expected: có lỗi validation cho `Username`.
  - `UT-AUTH-REG-006.2`
    - Input: `Username="ab"` (2 ký tự)
    - Expected: có lỗi validation cho `Username`.
  - `UT-AUTH-REG-006.3`
    - Input: `Username="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"` (33 ký tự)
    - Expected: có lỗi validation cho `Username`.
  - `UT-AUTH-REG-006.4`
    - Input: `Username="abc123"`
    - Expected: có lỗi validation cho `Username`.
  - `UT-AUTH-REG-006.5`
    - Input: `Username="abc_def"`
    - Expected: có lỗi validation cho `Username`.

### UT-AUTH-REG-007 - Email không hợp lệ bị từ chối

- Precondition:
  - Không có.
  - Các field khác dùng dữ liệu mẫu hợp lệ.
- Steps:
  1. Validate request cho từng subcase.
- Subcase:
  - `UT-AUTH-REG-007.1`
    - Input: `Email=""`
    - Expected: có lỗi validation cho `Email`.
  - `UT-AUTH-REG-007.2`
    - Input: `Email="not-an-email"`
    - Expected: có lỗi validation cho `Email`.
  - `UT-AUTH-REG-007.3`
    - Input: `Email="aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@example.com"` (256 ký tự)
    - Expected: có lỗi validation cho `Email`.

### UT-AUTH-REG-008 - Password không hợp lệ bị từ chối

- Precondition:
  - Không có.
  - Các field khác dùng dữ liệu mẫu hợp lệ.
- Steps:
  1. Validate request cho từng subcase.
- Subcase:
  - `UT-AUTH-REG-008.1`
    - Input: `Password="Ab1!efg"`, `ConfirmPassword="Ab1!efg"` (7 ký tự)
    - Expected: có lỗi validation cho `Password`.
  - `UT-AUTH-REG-008.2`
    - Input: `Password="abcdefg1!"`, `ConfirmPassword="abcdefg1!"`
    - Expected: có lỗi validation cho `Password`.
  - `UT-AUTH-REG-008.3`
    - Input: `Password="ABCDEFG1!"`, `ConfirmPassword="ABCDEFG1!"`
    - Expected: có lỗi validation cho `Password`.
  - `UT-AUTH-REG-008.4`
    - Input: `Password="Abcdefgh!"`, `ConfirmPassword="Abcdefgh!"`
    - Expected: có lỗi validation cho `Password`.
  - `UT-AUTH-REG-008.5`
    - Input: `Password="Abcdefg12"`, `ConfirmPassword="Abcdefg12"`
    - Expected: có lỗi validation cho `Password`.
  - `UT-AUTH-REG-008.6`
    - Input: `Password="Aa1!" + "b"*125` (129 ký tự), `ConfirmPassword` cùng giá trị
    - Expected: có lỗi validation cho `Password`.

### UT-AUTH-REG-009 - ConfirmPassword không khớp bị từ chối

- Precondition:
  - Không có.
- Input:
  - `Username`: `Player`
  - `Email`: `player@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd2`
- Steps:
  1. Validate request.
- Expected:
  - Có lỗi validation.
  - Lỗi liên quan đến `ConfirmPassword` (không khớp `Password`).

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&FullyQualifiedName~AuthServiceTests.Register"
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&FullyQualifiedName~RegisterRequestTests"
```

## Ghi chú

- Tuân theo tên test: `Method_Scenario_ExpectedResult`.
- Không mock `DbContext`; chỉ fake interface.
- Case UT-AUTH-REG-002 phải chứng minh không có side effect (`Add`/`SaveChanges`/`CreateTokens`).
