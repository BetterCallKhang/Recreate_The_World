# Acceptance Test (UAT) - SaveSlots / Create & Get

## Thông tin

- Feature: `save-slots`
- Function: `me`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Mỗi tài khoản người chơi lưu được nhân vật đã chọn lên máy chủ và khi đăng nhập lại sẽ nhận đúng nhân vật cùng chỉ số gốc của mình.

## Điều kiện tiên quyết

- API + PostgreSQL + Unity client đang chạy ổn định.

## Dữ liệu mẫu

- TK1 chọn Warrior (Raito), TK2 chọn Mage (Yuui).

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-SAVE-SLOT-001 | Chọn nhân vật ở lần đầu chơi và lần sau đăng nhập vào thẳng đúng nhân vật đó | TK mới chưa có save | 1. Đăng nhập TK1 -> chọn Warrior -> vào game. 2. Thoát và đăng nhập lại TK1. | TK1 + Warrior | Lần 1 mở chọn nhân vật và lưu thành công; lần 2 tải đúng Warrior không mất dữ liệu | <điền khi chạy> | Pass/Fail | TriLT | <ảnh/log> |
| AT-SAVE-SLOT-002 | Hai tài khoản khác nhau giữ hai nhân vật riêng biệt | Có TK1 và TK2 | 1. Chơi TK1 (Warrior). 2. Đăng nhập TK2 (Mage). | TK1 & TK2 | Mỗi tài khoản hiển thị đúng class và chỉ số riêng | <điền khi chạy> | Pass/Fail | TriLT | <ảnh/log> |

## Chi tiết case

### AT-SAVE-SLOT-001 - Lưu và khôi phục nhân vật

- Expected:
  - Nhân vật được lưu bền vững trong DB sau khi khởi động lại game.

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Không mất dữ liệu nhân vật khi đăng nhập lại.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Kiểm tra đồng bộ với `LoginController` và `CharacterSelectionController`.
