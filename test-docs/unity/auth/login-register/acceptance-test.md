# Acceptance Test (UAT) - Unity Auth / Login & Register

## Thông tin

- Feature: `auth`
- Function: `login-register`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Người chơi mới có thể đăng ký nhanh trong game và bắt đầu chọn nhân vật; người chơi cũ đăng nhập lại tiếp tục hành trình mượt mà.

## Điều kiện tiên quyết

- Bản build Windows hoặc Unity PlayMode + Backend API đang chạy.

## Dữ liệu mẫu

- Email mới cho đăng ký; TK1/TK2 cho đăng nhập.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-UNI-AUTH-001 | Người chơi mới đăng ký thành công và đi thẳng vào chọn nhân vật | API online | 1. Mở game -> Register -> điền thông tin -> bấm Register. | Tài khoản mới hợp lệ | Vào màn chọn nhân vật mượt mà, chữ và giao diện rõ nét | <điền khi chạy> | Pass/Fail | TriLT | <ảnh> |
| AT-UNI-AUTH-002 | Người chơi thao tác nhầm (bỏ trống, sai mật khẩu, mất mạng, bấm Back) vẫn dùng tiếp bình thường | API online / offline | 1. Thử nhập sai. 2. Bấm `Back to Login`. 3. Tắt server thử bấm lại. | Dữ liệu sai / tắt server | Thông báo dễ hiểu, không bao giờ kẹt nút hay văng game | <điền khi chạy> | Pass/Fail | TriLT | <ảnh> |

## Chi tiết case

### AT-UNI-AUTH-001 - Luồng người chơi mới

- Expected:
  - Không có lỗi hiển thị hay đứng game.

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Giao diện rõ ràng trên độ phân giải 960x540 và 1920x1080.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Khớp với màn hình Login/Register trong `MainMenuScene`.
