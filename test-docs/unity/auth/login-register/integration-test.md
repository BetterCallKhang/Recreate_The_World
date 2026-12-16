# Integration Test - Unity Auth / Login & Register

## Thông tin

- Feature: `auth`
- Function: `login-register`
- Cấp độ: Integration (PlayMode)
- Loại: Functional / Security
- Đối tượng kiểm thử: `MainMenuController`, `LoginController`, `RegisterController`, `AuthApiClient`, `SaveSlotApiClient`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử chuyển đổi giữa các Canvas (`_menuCanvas`, `_loginCanvas`, `_registerCanvas`), gọi API đăng ký/đăng nhập qua `AuthApiClient` và kiểm tra save slot sau đăng nhập.

## Môi trường

- Unity Editor `6000.3.29f1` (PlayMode) + Backend API `http://localhost:5000` + PostgreSQL dev.

## Dữ liệu mẫu

- Tài khoản mới chưa có save slot và tài khoản cũ đã có save slot.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-UNI-AUTH-001 | Đăng ký hợp lệ trong game gọi API 201 và chuyển `CharacterSelectionScene` | API và DB đang chạy | Nhập Username, Email mới, Password, ConfirmPassword khớp -> bấm `Register` | Nhận 201 từ API, chuyển sang `CharacterSelectionScene`, không lỗi Console | User mới xuất hiện trong bảng `users` | P1 | Planned | Manual PlayMode |
| IT-UNI-AUTH-002 | Đăng nhập tài khoản chưa có save (404) mở màn chọn nhân vật; tài khoản đã có save (200) vào Gameplay | Có TK chưa có save và TK đã có save | Đăng nhập từng tài khoản trên màn Login | TK mới mở `CharacterSelectionScene`; TK cũ mở scene gameplay kèm đúng class | `AuthSession` cập nhật đúng token tài khoản vừa đăng nhập | P1 | Planned | Manual PlayMode |
| IT-UNI-AUTH-003 | Tắt Backend API rồi bấm Login/Register không làm crash hay kẹt nút | Đã dừng Backend API | Nhập thông tin hợp lệ -> bấm `Login` / `Register` | Hiện thông báo không thể kết nối máy chủ; nút bấm bật lại `interactable=true` | Không có unhandled exception trong Unity Console | P1 | Planned | Manual PlayMode |

## Chi tiết case

### IT-UNI-AUTH-001 - Đăng ký trong game kết nối API thật

- Steps:
  1. Bật PostgreSQL và `npm run dotnet:run`.
  2. Mở `MainMenuScene` trong Unity PlayMode -> mở Register -> điền thông tin hợp lệ -> bấm `Register`.
- Expected:
  - Chuyển sang `CharacterSelectionScene`, nút không bị kẹt.

## Lệnh chạy

```text
Mở MainMenuScene trong Unity Editor -> bấm Play (khi Backend API đang chạy ở http://localhost:5000)
```

## Ghi chú

- Kiểm tra thêm cửa sổ `Console` để chắc chắn không có NullReferenceException.
