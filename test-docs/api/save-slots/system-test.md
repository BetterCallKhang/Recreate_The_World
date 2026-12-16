# System Test - SaveSlots / Create & Get

## Thông tin

- Feature: `save-slots`
- Function: `me`
- Cấp độ: System
- Loại: Functional / Security
- Đối tượng kiểm thử: `/api/save-slots/me` (black-box)
- Môi trường: `local` (`http://localhost:5000`)
- Tài liệu liên quan: `test-docs/template-system-test.md`

## Phạm vi

- Kiểm thử lưu và tải nhân vật/save slot gắn với tài khoản qua HTTP thật và từ Unity client.

## Điều kiện môi trường

- Base URL: `http://localhost:5000`
- Đã migrate `V1..V4` (có sẵn Raito, Zakor, Yuui trong bảng `characters`).

## Dữ liệu mẫu

```json
{
  "className": "Warrior",
  "slotIndex": 1,
  "saveName": "Raito"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Bước thực hiện | Dữ liệu test cụ thể | Kỳ vọng cụ thể | Kết quả thực tế | Bằng chứng | Trạng thái |
|---|---|---|---|---|---|---|---|---|
| ST-SAVE-SLOT-001 | Tài khoản mới tạo nhân vật và tải lại đúng dữ liệu | Đã đăng nhập lấy Bearer token | 1. Gọi `POST /api/save-slots/me` (`Warrior`). 2. Gọi `GET /api/save-slots/me`. | `className="Warrior"`, `slotIndex=1` | POST trả 201; GET trả 200 với `characterName="Raito"`, `baseHp=200`, `baseMana=100`, `baseAttack=15`, `baseDefense=150` | <điền khi chạy> | <response> | Planned |
| ST-SAVE-SLOT-002 | Truy cập không có token bị chặn 401 | API đang chạy | 1. Gọi `GET /api/save-slots/me` không gửi header `Authorization`. | Không có token | HTTP 401 Unauthorized | <điền khi chạy> | <response> | Planned |
| ST-SAVE-SLOT-003 | TK1 và TK2 lưu 2 class khác nhau không bị lẫn | Đã đăng nhập TK1 và TK2 | 1. TK1 lưu Warrior, TK2 lưu Mage. 2. Tải lại bằng từng token. | TK1 -> Warrior, TK2 -> Mage | TK1 nhận Raito (`200 HP`), TK2 nhận Yuui (`100 HP`) | <điền khi chạy> | <response> | Planned |

## Chi tiết case

### ST-SAVE-SLOT-001 - Tạo và tải lại save slot

- Expected:
  - Dữ liệu trả về khớp bảng `characters` và GDD v2.3.

## Ghi chú

- Kiểm tra cả khi đăng nhập lại trong Unity: tài khoản đã có save slot tự vào Gameplay, tài khoản chưa có (404) mở màn chọn nhân vật.
