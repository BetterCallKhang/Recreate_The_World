# Acceptance Test (UAT) - Unity Player / Character Selection

## Thông tin

- Feature: `player`
- Function: `character-selection`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Người chơi dễ dàng so sánh 3 lớp nhân vật (Warrior, Archer, Mage), chọn lớp yêu thích và bước vào màn chơi với đúng nhân vật đó.

## Điều kiện tiên quyết

- Game chạy ổn định ở Unity PlayMode / Windows Build.

## Dữ liệu mẫu

- 3 lớp nhân vật Raito, Zakor, Yuui.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-UNI-CS-001 | Người chơi xem thông tin 3 class và vào game đúng nhân vật mong muốn | Mở màn chọn nhân vật | 1. Bấm xem từng class. 2. Chọn 1 class và bấm `Start Journey`. | Warrior / Archer / Mage | Giao diện rõ ràng, phản hồi tức thì, vào đúng nhân vật đã chọn | <điền khi chạy> | Pass/Fail | TriLT | <ảnh> |

## Chi tiết case

### AT-UNI-CS-001 - Chọn nhân vật và bắt đầu hành trình

- Expected:
  - Trải nghiệm mượt mà, không nhầm class.

## Tiêu chí chấp nhận

- [ ] Tất cả 3 class chọn và vào game đúng hình ảnh + chỉ số.
- [ ] Không có lỗi Console.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Dùng cho nghiệm thu chức năng chọn nhân vật (`RTW-007`).
