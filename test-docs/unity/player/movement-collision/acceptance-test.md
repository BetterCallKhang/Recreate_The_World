# Acceptance Test (UAT) - Unity Player / Movement & Collision

## Thông tin

- Feature: `player`
- Function: `movement-collision`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Cảm giác điều khiển nhân vật nhạy, mượt, nhất quán cả WASD lẫn phím mũi tên và không bị kẹt tường/góc trong quá trình khám phá bản đồ.

## Điều kiện tiên quyết

- Bản build Windows hoặc Unity PlayMode trên map hoàn chỉnh.

## Dữ liệu mẫu

- Thao tác điều khiển tự do bằng bàn phím.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-UNI-MV-001 | Người chơi chạy vòng quanh bản đồ bằng WASD và phím mũi tên thoải mái, không kẹt tường | Map gameplay đang mở | 1. Chạy tự do qua hành lang, góc hẹp và mép bản đồ 2 phút. | WASD + phím mũi tên | Điều khiển mượt, animation đúng hướng, không kẹt hay xuyên tường | <điền khi chạy> | Pass/Fail | TriLT | <video/ghi chú> |

## Chi tiết case

### AT-UNI-MV-001 - Trải nghiệm điều khiển thực tế

- Expected:
  - Không gây khó chịu khi bám tường hoặc đổi hướng nhanh.

## Tiêu chí chấp nhận

- [ ] Tất cả case WASD, mũi tên, đi chéo và va chạm đều Pass.
- [ ] Không có lỗi kẹt góc hoặc đi xuyên ra ngoài bản đồ.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Dùng cho nghiệm thu `RTW-008` và `RTW-012`.
