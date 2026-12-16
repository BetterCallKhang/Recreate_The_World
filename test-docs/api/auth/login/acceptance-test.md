# Acceptance Test (UAT) - Auth / Login

## Thông tin

- Feature: `auth`
- Function: `login`
- Cấp độ: Acceptance (UAT)
- Hình thức: Thủ công (checklist)
- Stakeholder/Reviewer: PO / GVHD / QA (`TriLT`)
- Build/Version: `<commit/build>`
- Ngày kiểm tra: `<yyyy-mm-dd>`
- Tài liệu liên quan: `test-docs/template-acceptance-test.md`

## Mục tiêu nghiệp vụ

- Người chơi có thể đăng nhập bằng tài khoản của mình và chuyển đổi giữa nhiều tài khoản (TK1, TK2) mà không bị lẫn dữ liệu hay nhân vật.

## Điều kiện tiên quyết

- Môi trường: Local dev (API + PostgreSQL + Unity client)
- Tài khoản: TK1 (đã có nhân vật NV1), TK2 (đã có nhân vật NV2), TK bị khóa.

## Dữ liệu mẫu

- TK1: `tk1@example.com` / `Str0ng!Passw0rd`
- TK2: `tk2@example.com` / `Str0ng!Passw0rd`

## Checklist

| ID | Kịch bản nghiệp vụ | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Pass/Fail | Người kiểm tra | Ghi chú/Bằng chứng |
|---|---|---|---|---|---|---|---|---|---|
| AT-AUTH-LOG-001 | Đăng nhập TK1 load đúng dữ liệu TK1, đổi sang TK2 load đúng dữ liệu TK2 | Có TK1 và TK2 đã tạo nhân vật khác nhau | 1. Đăng nhập TK1. 2. Đăng xuất và đăng nhập TK2. | TK1 (Warrior) và TK2 (Mage) | Mỗi tài khoản chỉ nhận đúng dữ liệu và nhân vật của mình | <điền khi chạy> | Pass/Fail | TriLT | <ảnh/log> |
| AT-AUTH-LOG-002 | Nhập sai mật khẩu hoặc tài khoản bị khóa nhận thông báo rõ ràng | API đang chạy | 1. Nhập sai mật khẩu. 2. Nhập tài khoản bị khóa. | Mật khẩu sai / TK khóa | Báo lỗi rõ ràng, không treo màn hình, không làm lộ thông tin nội bộ | <điền khi chạy> | Pass/Fail | TriLT | <ảnh/log> |

## Chi tiết case

### AT-AUTH-LOG-001 - Chuyển đổi đa tài khoản

- Steps:
  1. Đăng nhập bằng TK1 và kiểm tra nhân vật đang hiển thị.
  2. Quay ra đăng nhập bằng TK2 và đối chiếu.
- Expected:
  - Dữ liệu hai tài khoản hoàn toàn độc lập.

## Tiêu chí chấp nhận

- [ ] Tất cả case ưu tiên cao đều Pass.
- [ ] Không có lỗi trộn lẫn dữ liệu giữa các tài khoản.
- [ ] Thông báo lỗi dễ hiểu cho người chơi.

## Kết luận UAT

- Quyết định: `Accepted / Rejected / Accepted with conditions`
- Lý do:
- Hạng mục cần xử lý tiếp:

## Ghi chú

- Viết bằng ngôn ngữ nghiệp vụ phục vụ nghiệm thu Sprint.
