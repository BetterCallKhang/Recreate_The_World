# Lấy save slot hiện tại của người chơi

> Design note nghiệp vụ, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong code (Swagger UI tại `/swagger`).
> Dòng `Endpoint` trong Metadata chỉ để tham chiếu; code là nguồn sự thật, không chép schema/response vào đây.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Lấy nhân vật / save slot hiện tại của tài khoản |
| Operation ID | `getMySaveSlot`, `listMySaveSlots`, `deleteMySaveSlot` |
| Endpoint | `GET /api/save-slots/me`, `GET /api/save-slots`, `DELETE /api/save-slots/{slotId}` |
| Module / domain | `SAVE_SLOTS` |
| Owner FE | Unity Client |
| Owner BE | Backend API |
| Ticket / issue | `feat/add-api` |
| Người review | FE, BE |
| Ngày chốt | `2026-12-15` |
| Liên quan | `login`, `createMySaveSlot` |

## 2. Mục đích và use case

Kiểm tra tài khoản vừa đăng nhập đã có nhân vật (save slot) hay chưa để quyết định điều hướng thẳng vào gameplay (`SampleScene`) hay sang màn chọn nhân vật (`CharacterSelectionScene`), đồng thời nạp chỉ số nhân vật từ DB vào phiên chơi hiện tại.

Use case:

1. Người chơi đăng nhập thành công (`login`), Unity client có Bearer access token.
2. Client gọi `getMySaveSlot` kèm header `Authorization: Bearer <accessToken>`.
3. Nếu nhận `200 OK`: client lưu `CharacterClass` và chỉ số nhân vật vào `CharacterSelectionSession`, chuyển `GameState.Playing` và load `SampleScene`.
4. Nếu nhận `404 Not Found`: tài khoản chưa tạo nhân vật, client chuyển sang `CharacterSelectionScene`.

Ngoài phạm vi: quản lý nhiều slot đồng thời trên UI, xóa save slot, đồng bộ vị trí/inventory chi tiết trong `payload`.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `login` | Cấp Bearer access token để xác thực user |
| `getMySaveSlot` | Kiểm tra và tải save slot chính (ưu tiên `slot_index` nhỏ nhất) của user |
| `createMySaveSlot` | Tạo mới save slot khi user chưa có nhân vật |

Không chép schema ở đây. Chi tiết field xem Swagger UI (`/swagger`).

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Bắt buộc có JWT hợp lệ chứa `sub` / `NameIdentifier` dạng UUID | Nếu thiếu hoặc sai định dạng trả `401 Unauthorized` |
| 2 | Truy vấn chuỗi `save_slot` -> `player_saves` -> `player_characters` -> `characters` theo `user_id`, ưu tiên bản ghi mới cập nhật nhất (`updated_at DESC, slot_index ASC`) | Trả `200 OK` kèm `playerSaveId`, `playerCharacterId`, dữ liệu save và chỉ số gốc của class nhân vật |
| 3 | User chưa có bất kỳ bản ghi nào trong `save_slot` | Trả `404 Not Found` |

Ghi chú:

- Thao tác chỉ đọc (`AsNoTracking`), không thay đổi dữ liệu trong DB.
- Không có side effect sang module khác.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema không diễn đạt được. Ràng buộc định dạng đã nằm trong DTO và Swagger doc.

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| Claim `sub` / `NameIdentifier` | Phải tồn tại trong JWT và parse được sang `Guid` | `AUTH_UNAUTHENTICATED` |

## 6. Cách FE xử lý lỗi

Chỉ liệt kê mã lỗi riêng của feature; mã nền xem `README.md` mục 7.1.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `401` | `AUTH_UNAUTHENTICATED` | Token thiếu, sai hoặc hết hạn | Xóa phiên đăng nhập hoặc yêu cầu đăng nhập lại |
| `404` | `RESOURCE_NOT_FOUND` | Tài khoản chưa từng chọn/tạo nhân vật | Không báo lỗi; điều hướng sang `CharacterSelectionScene` |
| `500` | `INTERNAL_ERROR` | Lỗi server | Fallback về `CharacterSelectionScene`, ghi log kèm `traceId` |

## 7. Ví dụ luồng

```text
Client → POST /api/auth/login
       ← 200 AuthTokenResponse
       → GET /api/save-slots/me (Authorization: Bearer <accessToken>)
       ← 200 SaveSlotResponse   → nạp CharacterSelectionSession → load SampleScene
       (hoặc)
       ← 404 Not Found          → load CharacterSelectionScene
```

Client nên gọi `getMySaveSlot` ngay sau khi `login` thành công và trước khi quyết định scene đích. Nếu lỗi mạng hoặc server `5xx`, fallback về `CharacterSelectionScene` và ghi log cảnh báo.

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Có` (`GET` chỉ đọc) |
| `Idempotency-Key` | `Không dùng` |
| Thời gian lưu key | Không áp dụng |
| Retry an toàn | Có thể retry khi lỗi mạng, `429`, `500`, `503` theo `README.md` mục 10 |
| Rate limit | Mặc định theo hệ thống |

## 9. Version và migration

Đây là version đầu tiên, chưa có thay đổi breaking.

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm operation `getMySaveSlot` | Tương thích ngược | Tăng `MINOR` |
| Thêm field tùy chọn vào response (ví dụ vị trí, inventory) | Tương thích ngược | Tăng `MINOR` |
