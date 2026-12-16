# Acceptance Test (UAT) - Unity Combat / Damage Calculator

## Thông tin

- Feature: `combat`
- Function: `damage-calculator`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: QA (`TriLT`) / PO
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Hệ thống sát thương và khắc chế nguyên tố cân bằng, dễ hiểu, giúp người chơi cảm nhận rõ lợi thế khi chọn đúng nguyên tố và nâng cấp trang bị.

## Điều kiện tiên quyết

- Bản game có đủ chiến đấu và quái/Boss (Sprint 1-2).

## Dữ liệu mẫu

- 3 class chiến đấu với quái hệ Hỏa/Thủy/Băng và Boss.

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-UNI-DMG-001 | Người chơi đánh quái và Boss cảm nhận rõ chênh lệch giữa đòn khắc chế, đòn thường và miễn nhiễm | Combat & Boss sẵn sàng | 1. Thử đánh thường, chí mạng, khắc chế và cùng hệ Boss. | 3 class + 3 nguyên tố | Số sát thương nhất quán, không xuất hiện số âm hoặc `NaN` | <điền khi chạy> | Pass/Fail | TriLT | <ảnh/log> |

## Chi tiết case

### AT-UNI-DMG-001 - Cân bằng chiến đấu

- Expected:
  - Phản hồi sát thương rõ ràng, nhất quán với GDD v2.3.

## Tiêu chí chấp nhận

- [ ] Tất cả EditMode test `DamageCalculatorTests` pass.
- [ ] Chiến đấu thực tế không phát sinh số âm, `NaN` hay bỏ qua miễn nhiễm Boss.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Nghiệm thu cho `RTW-018` và `RTW-020`.
