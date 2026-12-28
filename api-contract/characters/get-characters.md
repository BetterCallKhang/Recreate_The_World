# Lấy danh sách và chỉ số gốc của nhân vật

> Design note nghiệp vụ. Sau khi triển khai, xem schema và ví dụ phản hồi trên Swagger UI tại `/swagger`.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Hiển thị chỉ số gốc của Warrior, Archer và Mage tại màn chọn nhân vật |
| Operation ID | `listCharacters` |
| Endpoint | `GET /api/characters` |
| Module / domain | `CHARACTERS` |
| Owner FE | Hồng Mai  |
| Owner BE | Chờ phân công |
| Ticket / issue | [API List 2.1 – F02](../api-list.md) |
| Người review |    Hồng Mai|
| Ngày chốt | Chờ duyệt |
| Liên quan | `getMySaveSlot`, `createMySaveSlot` |

## 2. Mục đích và use case

Unity lấy chỉ số gốc từ bảng `characters` trong PostgreSQL thay cho ScriptableObject để người chơi so sánh ba class trước khi tạo bản lưu.

1. Khi mở `CharacterSelectionScene`, Unity gọi `listCharacters` một lần và lưu tạm kết quả đến khi rời màn hình.
2. Khi người chơi đổi class, Unity tra theo `className` để hiển thị HP, MP, ATK và DEF mà không gọi lại API.
3. Khi người chơi nhấn **Start Journey**, Unity gọi `createMySaveSlot` với class đã chọn.

Unity tiếp tục quản lý ảnh và icon. Phạm vi này không bao gồm quản trị nhân vật, kỹ năng hay cập nhật chỉ số trong gameplay.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| [`getMySaveSlot`](../save-slots/get-my-save-slot.md) | Kiểm tra bản lưu sau đăng nhập. Nếu đã có nhân vật, vào thẳng gameplay. |
| `listCharacters` | Lấy danh sách nhân vật kèm chỉ số để chọn class. |
| [`createMySaveSlot`](../save-slots/create-my-save-slot.md) | Lưu class người chơi xác nhận. |

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Dữ liệu `Public`, không yêu cầu JWT | Chỉ đọc bảng `characters`, không ghi bản lưu. |
| 2 | Chỉ lấy nhân vật có `is_active = true` | Trả `200 OK` theo phân trang chung. Trang mặc định đủ chứa ba class hiện tại. |
| 3 | Mỗi nhân vật có ID, tên, class, mô tả và chỉ số gốc | Không cộng trang bị, hiệu ứng hay tiến trình cá nhân. |

Chín chỉ số gồm HP, mana (MP), tấn công, phòng thủ, tốc độ đánh, tốc độ di chuyển, tỉ lệ chí mạng, sát thương chí mạng và hồi mana.

## 5. Validation nghiệp vụ

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| Không có nhân vật đang hoạt động | Trả danh sách rỗng. | Không áp dụng |
| Thiếu một class | Unity chỉ cho chọn các class có dữ liệu. | Không áp dụng |
| Chỉ số bằng 0 hoặc mô tả trống | Giữ nguyên giá trị, kể cả tỉ lệ chí mạng 0% của Mage. | Không áp dụng |

## 6. Cách FE xử lý lỗi

Khóa **Start Journey** khi đang tải hoặc chưa có lựa chọn hợp lệ. Không dùng chỉ số từ ScriptableObject khi tải lỗi.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `200` | — | Danh sách rỗng | Hiển thị “Chưa có nhân vật để chọn”. |
| `500` | `INTERNAL_ERROR` | Lỗi máy chủ | Ghi lại `traceId`, hiển thị “Không tải được chỉ số nhân vật” và nút **Thử lại**. |
| `503` | `SERVICE_UNAVAILABLE` | Dịch vụ tạm ngừng | Thông báo thử lại sau, tuân thủ `Retry-After` nếu có. |
| — | — | Mất kết nối hoặc hết thời gian chờ | Hiển thị nút **Thử lại**. |

## 7. Ví dụ luồng

```text
Client → GET /api/characters
       ← 200 OK · Warrior (Raito), Archer (Zakor), Mage (Yuui)
       → Chọn Archer → hiển thị HP 120, MP 120, ATK 20, DEF 70
       → Nhấn Start Journey → POST /api/save-slots/me
```

Ví dụ dùng dữ liệu mẫu [V2](../../database/migrations/V2__seed_default_characters.sql) và [V4](../../database/migrations/V4__set_mana_gen_for_seed_characters.sql). Unity hiển thị giá trị thực tế từ API.

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | Có (`GET` chỉ đọc) |
| `Idempotency-Key` | Không dùng |
| Thời gian lưu key | Không áp dụng |
| Retry an toàn | Lỗi mạng, `429`, `500`, `503` theo [README mục 10](../README.md) |
| Rate limit | Mặc định theo hệ thống |

## 9. Version và migration

Dùng bảng `characters` hiện có. Không cần migration hay thay đổi API lưu nhân vật.

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm operation `listCharacters` | Tương thích ngược | Tăng `MINOR` |
