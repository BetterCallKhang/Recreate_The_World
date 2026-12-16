# Integration Test - Unity Combat / Damage Calculator

## Thông tin

- Feature: `combat`
- Function: `damage-calculator`
- Cấp độ: Integration (PlayMode)
- Loại: Functional
- Đối tượng kiểm thử: Kết nối Hitbox/Hurtbox -> `DamageCalculator` -> trừ HP quái & Floating Damage
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử khi triển khai xong Sprint 1 (`RTW-015..018`): đòn đánh vũ khí gọi đúng `DamageCalculator` và trừ đúng HP trên mục tiêu.

## Môi trường

- Unity Editor `6000.3.29f1` (PlayMode); scene combat với Slime Hỏa.

## Dữ liệu mẫu

- Player Lv1 tấn công Slime Hỏa với chỉ số cấu hình biết trước.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-UNI-DMG-001 | Đòn đánh trúng Hurtbox trừ đúng HP theo `DamageCalculator` và chỉ đánh 1 lần/đòn | Đã có hệ thống đánh thường và Slime Hỏa (Sprint 1) | Đánh 1 đòn vào Slime Hỏa | HP mục tiêu giảm đúng bằng giá trị công thức; Floating Damage hiển thị khớp | Không trừ HP 2 lần trong cùng 1 cú đánh | P1 | Planned | Chờ Sprint 1 (`RTW-016`) |

## Chi tiết case

### IT-UNI-DMG-001 - Tích hợp công thức sát thương với chiến đấu

- Expected:
  - HP giảm khớp với số sát thương hiển thị.

## Lệnh chạy

```text
Chạy PlayMode khi hoàn thành RTW-015..RTW-018 ở Sprint 1.
```

## Ghi chú

- Khớp `TC-CB-004`, `TC-CB-005`, `TC-CB-006` trong `Report5_Test Report.xlsx`.
