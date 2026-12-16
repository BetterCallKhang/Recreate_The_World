# System Test - Unity Auth / Login & Register

## Thông tin

- Feature: `auth`
- Function: `login-register`
- Cấp độ: System
- Loại: Functional / UI / Usability
- Đối tượng kiểm thử: Màn hình Menu, Login và Register trong Unity client (black-box)
- Môi trường: Unity Editor PlayMode / Windows Standalone Build
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Kiểm thử toàn bộ nút bấm, điều hướng (`Back to Login`), kiểm tra bỏ trống, sai `Confirm Password`, trùng email và đăng nhập đa tài khoản trên giao diện game.

## Điều kiện môi trường

- Unity Editor `6000.3.29f1` + Backend API `http://localhost:5000`.

## Dữ liệu mẫu

- Tài khoản test hợp lệ `tk1@example.com`, `tk2@example.com`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-UNI-AUTH-001 | Bấm `Back to Login` từ màn Register quay về màn Login gọn gàng | Đang ở màn Register | 1. Mở màn Register không nhập gì (hoặc sau khi có lỗi). 2. Bấm `Back to Login`. 3. Mở lại Register. | Không nhập dữ liệu | Ẩn hẳn màn Register, hiện đúng màn Login, không chồng Canvas, không gửi request API | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-AUTH-002 | Bỏ trống ô hoặc nhập sai `Confirm Password` hiện lỗi ngay tại client | Đang ở màn Register | 1. Để trống ô rồi bấm `Register`. 2. Nhập `Confirm Password` khác `Password` rồi bấm `Register`. | Ô trống / `ConfirmPassword != Password` | Hiện thông báo `"Vui lòng nhập đầy đủ thông tin đăng ký."` / `"Mật khẩu xác nhận không khớp."`, không treo nút | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-AUTH-003 | Đăng ký email trùng hiện thông báo lỗi 409 rõ ràng | Email đã tồn tại trong DB | 1. Nhập email đã đăng ký + mật khẩu hợp lệ. 2. Bấm `Register`. | Email đã tồn tại | Hiện lỗi email đã sử dụng, nút `Register` bấm lại được | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-AUTH-004 | Đăng nhập TK1 rồi chuyển sang TK2 không bị dính dữ liệu cũ | Có TK1 và TK2 | 1. Đăng nhập TK1 -> kiểm tra nhân vật. 2. Quay về MainMenu -> đăng nhập TK2. | TK1 & TK2 | TK2 tải đúng dữ liệu của TK2, không còn dấu vết TK1 | <điền khi chạy> | <screenshot/log> | Planned |

## Chi tiết case

### ST-UNI-AUTH-001 - Điều hướng `Back to Login`

- Steps:
  1. Vào `MainMenuScene` -> mở màn hình Register.
  2. Bấm nút `Back to Login`.
  3. Quan sát màn hình và Unity Console.
- Expected:
  - Chuyển về Login mượt mà; ghi nhận lỗi UX nếu mở lại Register vẫn còn dính thông báo lỗi cũ.

## Ghi chú

- Tương ứng sheet `P01_Game_Auth_UI` trong `Report5_Test Report.xlsx`.
