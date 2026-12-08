# Acceptance Test (UAT) - Auth / Register

## Thông tin

- Feature: `auth`
- Function: `register`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: `<tên/vai trò>`
- Build/Version: `<tag/commit>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `docs/testing.md`, `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Người chơi mới có thể tạo tài khoản bằng thông tin hợp lệ.
- Hệ thống ngăn đăng ký khi dữ liệu không hợp lệ hoặc email đã được sử dụng.
- Tài khoản vừa đăng ký có thể dùng để đăng nhập.

## Điều kiện tiên quyết

- Môi trường: `UAT/staging` (hoặc local demo có API + DB chạy thật).
- Có giao diện/ công cụ để thực hiện đăng ký và đăng nhập (UI hoặc API client theo kịch bản UAT).
- Có 1 email chưa tồn tại để test đăng ký mới.
- Có 1 email đã tồn tại để test trùng email.

## Dữ liệu mẫu

- Tài khoản hợp lệ:
  - Username: `Player`
  - Email: `player.uat@example.com`
  - Password: `Str0ng!Passw0rd`
  - ConfirmPassword: `Str0ng!Passw0rd`

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Kỳ vọng | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|
| AT-AUTH-REG-001 | Đăng ký tài khoản mới thành công | Email `player.uat@example.com` chưa được dùng | 1. Mở luồng đăng ký. 2. Nhập Username=`Player`, Email=`player.uat@example.com`, Password=`Str0ng!Passw0rd`, ConfirmPassword=`Str0ng!Passw0rd`. 3. Xác nhận đăng ký. | Đăng ký thành công; hệ thống tạo tài khoản mới; người dùng nhận kết quả thành công theo giao diện/luồng đã thiết kế; không có lỗi hệ thống | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |
| AT-AUTH-REG-002 | Không cho đăng ký khi email đã tồn tại | Email `player.uat@example.com` đã đăng ký thành công | 1. Mở luồng đăng ký. 2. Nhập Username=`PlayerTwo`, Email=`player.uat@example.com`, Password=`Str0ng!Passw0rd`, ConfirmPassword=`Str0ng!Passw0rd`. 3. Xác nhận đăng ký. | Đăng ký bị từ chối; người dùng thấy thông báo email đã được sử dụng (hoặc thông báo tương đương); không tạo tài khoản trùng | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |
| AT-AUTH-REG-003 | Không cho đăng ký khi dữ liệu không hợp lệ | Không có | Thực hiện các subcase `.1` - `.4` | Mỗi subcase đều bị từ chối với thông báo lỗi rõ ràng; không tạo tài khoản | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |
| AT-AUTH-REG-004 | Tài khoản vừa đăng ký có thể đăng nhập | AT-AUTH-REG-001 đã pass | 1. Mở luồng đăng nhập. 2. Nhập Email=`player.uat@example.com`, Password=`Str0ng!Passw0rd`. 3. Xác nhận đăng nhập. | Đăng nhập thành công bằng tài khoản vừa tạo | <điền khi chạy> | Pass/Fail | <tên> | <ảnh/log/link> |

## Chi tiết case

### AT-AUTH-REG-001 - Đăng ký tài khoản mới thành công

- Precondition:
  - Email `player.uat@example.com` chưa tồn tại.
- Input:
  - `Username`: `Player`
  - `Email`: `player.uat@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Mở luồng đăng ký.
  2. Nhập đầy đủ thông tin hợp lệ.
  3. Xác nhận đăng ký.
- Expected:
  - Đăng ký thành công.
  - Không hiển thị lỗi validation.
  - Tài khoản mới sẵn sàng để đăng nhập.

### AT-AUTH-REG-002 - Không cho đăng ký khi email đã tồn tại

- Precondition:
  - Email `player.uat@example.com` đã có tài khoản.
- Input:
  - `Username`: `PlayerTwo`
  - `Email`: `player.uat@example.com`
  - `Password`: `Str0ng!Passw0rd`
  - `ConfirmPassword`: `Str0ng!Passw0rd`
- Steps:
  1. Mở luồng đăng ký.
  2. Nhập email đã tồn tại và các thông tin còn lại hợp lệ.
  3. Xác nhận đăng ký.
- Expected:
  - Đăng ký bị từ chối.
  - Người dùng thấy thông báo email đã được sử dụng (hoặc thông báo nghiệp vụ tương đương).
  - Không tạo thêm tài khoản mới.

### AT-AUTH-REG-003 - Không cho đăng ký khi dữ liệu không hợp lệ

- Precondition:
  - Không có.
- Steps:
  1. Thực hiện từng subcase.
  2. Quan sát kết quả.
- Subcase:
  - `AT-AUTH-REG-003.1`
    - Input: `Email="not-an-email"`, các field khác hợp lệ.
    - Expected: đăng ký bị từ chối; có thông báo lỗi email không hợp lệ.
  - `AT-AUTH-REG-003.2`
    - Input: `Password="weak"`, `ConfirmPassword="weak"`, các field khác hợp lệ.
    - Expected: đăng ký bị từ chối; có thông báo lỗi mật khẩu không đạt yêu cầu.
  - `AT-AUTH-REG-003.3`
    - Input: `Password="Str0ng!Passw0rd"`, `ConfirmPassword="Different!Passw0rd1"`, các field khác hợp lệ.
    - Expected: đăng ký bị từ chối; có thông báo lỗi xác nhận mật khẩu không khớp.
  - `AT-AUTH-REG-003.4`
    - Input: bỏ trống `Username`, `Email`, `Password`, `ConfirmPassword`.
    - Expected: đăng ký bị từ chối; có thông báo lỗi cho các trường bắt buộc.

### AT-AUTH-REG-004 - Tài khoản vừa đăng ký có thể đăng nhập

- Precondition:
  - AT-AUTH-REG-001 đã pass.
- Input:
  - `Email`: `player.uat@example.com`
  - `Password`: `Str0ng!Passw0rd`
- Steps:
  1. Mở luồng đăng nhập.
  2. Nhập email/password vừa đăng ký.
  3. Xác nhận đăng nhập.
- Expected:
  - Đăng nhập thành công.
  - Người dùng vào được luồng đã xác thực theo thiết kế sản phẩm.

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Không có lỗi blocker/critical chưa có phương án xử lý.
- [ ] Hành vi khớp quy tắc nghiệp vụ đã thống nhất.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:
