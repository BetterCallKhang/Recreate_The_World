# Tạo hoặc cập nhật save slot của người chơi

> Design note nghiệp vụ, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong code (Swagger UI tại `/swagger`).
> Dòng `Endpoint` trong Metadata chỉ để tham chiếu; code là nguồn sự thật, không chép schema/response vào đây.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Tạo hoặc cập nhật nhân vật / save slot cho tài khoản |
| Operation ID | `createMySaveSlot` |
| Endpoint | `POST /api/save-slots/me` |
| Module / domain | `SAVE_SLOTS` |
| Owner FE | Unity Client |
| Owner BE | Backend API |
| Ticket / issue | `feat/add-api` |
| Người review | FE, BE |
| Ngày chốt | `2026-12-15` |
| Liên quan | `getMySaveSlot`, `login` |

## 2. Mục đích và use case

Lưu lựa chọn class nhân vật của người chơi vào bộ bảng mới `save_slot` -> `player_saves` -> `player_characters` trong PostgreSQL khi người chơi hoàn tất chọn nhân vật ở `CharacterSelectionScene`, để các lần đăng nhập sau có thể vào thẳng gameplay.

Use case:

1. Người chơi chọn class (`warrior`, `archer`, hoặc `mage`) tại `CharacterSelectionScene` và bấm **Start Journey**.
2. Unity client gọi `createMySaveSlot` kèm `Authorization: Bearer <accessToken>` và `className` (cùng `slotIndex` mặc định `1`).
3. Server khởi tạo hoặc cập nhật save slot theo chỉ số gốc của class trong bảng `characters` và trả `201 Created`.
4. Client cập nhật `CharacterSelectionSession` từ response và chuyển sang `SampleScene`.

Ngoài phạm vi: cập nhật tiến độ giữa trận (HP/Mana/Coins/Payload khi đang chơi), xóa save slot.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `login` | Cấp Bearer access token để xác thực user |
| `createMySaveSlot` | Tạo mới hoặc ghi đè save slot theo `slotIndex` của user |
| `getMySaveSlot` | Đọc lại save slot ở các lần đăng nhập tiếp theo |

Không chép schema ở đây. Chi tiết field xem Swagger UI (`/swagger`).

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Bắt buộc có JWT hợp lệ chứa `sub` / `NameIdentifier` dạng UUID | Nếu thiếu hoặc sai định dạng trả `401 Unauthorized` |
| 2 | Chuẩn hóa `className` (`Trim().ToLowerInvariant()`) và tra cứu trong bảng `characters` | Không tìm thấy class tương ứng -> trả `400 Bad Request` (`VALIDATION_INVALID_REQUEST`) |
| 3 | Kiểm tra bản ghi tồn tại trong `save_slot` theo cặp `(user_id, slot_index)` | Chưa có: tạo mới đồng bộ `save_slot`, `player_saves` và `player_characters` (`level = 1`, `gold = 0`, `lives_remaining = 3`, `play_time_seconds = 0`, HP/Mana bằng chỉ số gốc của `Character`). Đã có: ghi đè `save_name` và cập nhật `player_characters` theo `Character` mới, cập nhật `updated_at` |
| 4 | Nếu `saveName` rỗng hoặc toàn khoảng trắng | Mặc định lấy `character.Name` |

Ghi chú:

- Thứ tự kiểm tra: xác thực JWT -> validate DTO -> kiểm tra `className` tồn tại trong `characters` -> upsert `save_slots`.
- Transaction boundary: thao tác ghi đơn bảng trên `save_slots` trong một lần `SaveChangesAsync`.
- Trường hợp biên: gọi lặp lại cùng `(userId, slotIndex)` sẽ ghi đè slot đó thay vì tạo trùng do unique constraint `(user_id, slot_index)`.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema không diễn đạt được. Ràng buộc định dạng đã nằm trong DTO và Swagger doc.

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| `className` | Phải khớp một `class_name` hiện có trong bảng `characters` (hiện hỗ trợ: `warrior`, `archer`, `mage`) | `VALIDATION_INVALID_REQUEST` |
| `slotIndex` | Phải nằm trong khoảng `1..3` (mặc định `1`) | `VALIDATION_INVALID_REQUEST` |

## 6. Cách FE xử lý lỗi

Chỉ liệt kê mã lỗi riêng của feature; mã nền xem `README.md` mục 7.1.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | `className` không tồn tại hoặc `slotIndex` ngoài phạm vi `1..3` | Ghi log cảnh báo / hiển thị thông báo lỗi cho người chơi |
| `401` | `AUTH_UNAUTHENTICATED` | Token thiếu, sai hoặc hết hạn | Xóa phiên đăng nhập, yêu cầu người chơi đăng nhập lại |
| `500` | `INTERNAL_ERROR` | Lỗi server | Hiện lỗi chung, ghi log kèm `traceId` |

## 7. Ví dụ luồng

```text
Client → POST /api/save-slots/me (Authorization: Bearer <accessToken>, { className, slotIndex })
       ← 201 SaveSlotResponse
       → cập nhật CharacterSelectionSession
       → load SampleScene
```

Nếu người chơi đang test offline (chưa có access token), client bỏ qua bước gọi API và dùng dữ liệu local (ScriptableObject) để vào `SampleScene`.

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Có` (upsert theo cặp `(user_id, slot_index)`) |
| `Idempotency-Key` | `Không dùng` |
| Thời gian lưu key | Không áp dụng |
| Retry an toàn | Có thể retry khi lỗi mạng, `429`, `500`, `503` theo `README.md` mục 10 |
| Rate limit | Mặc định theo hệ thống |

## 9. Version và migration

Đây là version đầu tiên, chưa có thay đổi breaking.

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm operation `createMySaveSlot` | Tương thích ngược | Tăng `MINOR` |
| Thêm field tùy chọn vào request/response | Tương thích ngược | Tăng `MINOR` |
