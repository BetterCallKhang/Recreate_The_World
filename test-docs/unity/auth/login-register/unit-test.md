# Unit Test - Unity Auth / Login & Register

## Thông tin

- Feature: `auth`
- Function: `login-register`
- Cấp độ: Unit (EditMode)
- Loại: Functional / Security
- Đối tượng kiểm thử: `AuthSession` (`ValidateLoginInput`, `SetTokens`, `Clear`)
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử logic thuần C# trong `Game.Core.Services.AuthSession`: validate email/password cơ bản trước khi gửi API, lưu và xóa trạng thái token phiên đăng nhập.
- Không gồm: `MonoBehaviour` UI (`LoginController`, `RegisterController`), gọi mạng thật.

## Môi trường và giả lập

- Test framework: Unity Test Framework (NUnit - EditMode)
- Assembly: `Game.Tests.Core` (`Assets/Tests/Core/AuthSessionTests.cs`)

## Dữ liệu mẫu

- Email hợp lệ: `player@example.com`, Password hợp lệ: `Str0ng!Passw0rd`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-UNI-AUTH-001 | Từ chối email hoặc password không hợp lệ | `AuthSession.Clear()` | Email rỗng, thiếu `@`, password rỗng | `ValidateLoginInput` trả `false` kèm thông báo lỗi không rỗng | Functional | P1 | Automated | `AuthSessionTests.ValidateLoginInput_RejectsInvalidInputs` |
| UT-UNI-AUTH-002 | Chấp nhận email và password hợp lệ | `AuthSession.Clear()` | `player@example.com` + `Str0ng!Passw0rd` | `ValidateLoginInput` trả `true`, thông báo lỗi rỗng | Functional | P1 | Automated | `AuthSessionTests.ValidateLoginInput_AcceptsValidEmailAndPassword` |
| UT-UNI-AUTH-003 | Lưu và xóa token cập nhật đúng trạng thái xác thực | `AuthSession.Clear()` | `SetTokens("access", "refresh", email)` rồi `Clear()` | Sau `SetTokens`: `IsAuthenticated=true`; sau `Clear`: `IsAuthenticated=false`, token rỗng | Security/Functional | P1 | Automated | `AuthSessionTests.SetTokens_AndClear_UpdatesAuthenticationState` |

## Chi tiết case

### UT-UNI-AUTH-001 - Từ chối input đăng nhập không hợp lệ

- Steps:
  1. Mở Unity Editor -> `Window > General > Test Runner` -> tab `EditMode`.
  2. Chạy `AuthSessionTests`.
- Expected:
  - 3/3 test trong `AuthSessionTests` đạt màu xanh.

## Lệnh chạy

```text
Unity Editor -> Window -> General -> Test Runner -> EditMode -> Run Selected (AuthSessionTests)
```

## Ghi chú

- Logic xác thực mật khẩu và cấp JWT thực sự được kiểm thử unit ở `test-docs/api/auth/`.
