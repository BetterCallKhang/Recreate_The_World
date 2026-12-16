# System Test - Unity Combat / Damage Calculator

## Thông tin

- Feature: `combat`
- Function: `damage-calculator`
- Cấp độ: System
- Loại: Functional
- Đối tượng kiểm thử: Sát thương chiến đấu và khắc chế nguyên tố trong game (black-box)
- Môi trường: Unity Editor PlayMode / Windows Build (Sprint 1-2)
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Xác nhận người chơi nhìn thấy số sát thương hợp lý, chí mạng nổi bật, khắc chế nguyên tố rõ rệt và hiện `IMMUNE` khi đánh cùng hệ vào Boss.

## Điều kiện môi trường

- Bản chạy có hệ thống Combat & Elemental Advantage (Sprint 1-2).

## Dữ liệu mẫu

- Đánh thường (0 Mana) và kỹ năng Hỏa/Thủy/Băng vào quái & Boss.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-UNI-DMG-001 | Đòn khắc chế gây sát thương gấp 1.5 lần đòn trung tính và hiện phản hồi rõ | Có quái hệ Băng/Thủy/Hỏa (Sprint 2) | 1. Dùng kỹ năng Hỏa đánh quái Băng và quái thường. 2. So sánh sát thương. | Kỹ năng Hỏa vs quái Băng | Sát thương lên quái Băng gấp ~1.5x | <điền khi chạy> | <screenshot> | Planned |
| ST-UNI-DMG-002 | Đánh kỹ năng cùng hệ vào Boss hiện `IMMUNE` và không trừ máu | Trận Boss Malakor/Oceanus/Glacial Colossus | 1. Dùng kỹ năng Hỏa đánh Boss Malakor. | Kỹ năng Hỏa vs Malakor | Hiện chữ `IMMUNE`, Boss mất `0` HP | <điền khi chạy> | <screenshot> | Planned |

## Chi tiết case

### ST-UNI-DMG-002 - Miễn nhiễm nguyên tố của Boss

- Expected:
  - Không gây sát thương và hiển thị rõ chữ `IMMUNE`.

## Ghi chú

- Khớp sheet `S1_02_Combat_System` và `S2_01_Element_Status` trong `Report5_Test Report.xlsx`.
