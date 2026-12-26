# Lấy và đồng bộ Inventory / Trang bị vũ khí của người chơi

> Design note nghiệp vụ, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong code (Swagger UI tại `/swagger`).
> Dòng `Endpoint` trong Metadata chỉ để tham chiếu; code là nguồn sự thật, không chép schema/response vào đây.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Đọc và đồng bộ túi đồ (Inventory) cùng trạng thái trang bị vũ khí / giáp theo `playerSaveId` |
| Operation ID | `getPlayerInventory`, `syncPlayerInventory` |
| Endpoint | `GET /api/player-saves/{playerSaveId}/inventory`, `PUT /api/player-saves/{playerSaveId}/inventory` |
| Module / domain | `INVENTORY` |
| Owner FE | Unity Client / User Web |
| Owner BE | Backend API |
| Ticket / issue | `feat/player-vfx` |
| Người review | FE, BE |
| Ngày chốt | `2026-12-26` |
| Liên quan | `listItems`, `getItemWeapon`, `getMySaveSlot` |

## 2. Mục đích và use case

Cho phép Unity Client và User Web đọc danh sách vật phẩm hiện có trong túi đồ của một `player_save`, xác định vũ khí/giáp đang trang bị, và đồng bộ lại túi đồ khi người chơi nhặt vật phẩm, tiêu hao vật phẩm hoặc đổi vũ khí mới (bỏ vũ khí cũ).

Use case:

1. Khi vào game hoặc mở màn hình túi đồ, client gọi `getPlayerInventory` để lấy toàn bộ `player_items` kèm thông tin `weapon` (nếu là vũ khí) và `equippedWeaponItemId`.
2. Khi người chơi nhặt vũ khí mới, đổi vũ khí đang trang bị, dùng bình hồi phục hoặc thu thập nguyên liệu, client gọi `syncPlayerInventory` để đồng bộ trạng thái túi đồ lên PostgreSQL (`player_items`, `player_weapons`, `player_armors`, `player_consumables`).

Ngoài phạm vi: không xử lý giao dịch mua/bán NPC hay trừ vàng trong endpoint này; không gọi `PUT` trên từng frame combat.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `getPlayerInventory` | Trả về toàn bộ túi đồ, vũ khí đang trang bị và giáp đang mặc của `playerSaveId` |
| `syncPlayerInventory` | Đồng bộ danh sách vật phẩm và trạng thái `isEquipped` của vũ khí/giáp cho `playerSaveId` |

Không chép schema ở đây. Chi tiết field xem Swagger UI (`/swagger`).

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Yêu cầu JWT access token (`[Authorize]`) | Thiếu/hết hạn token: `401 Unauthorized` |
| 2 | Chỉ chủ sở hữu `player_saves.user_id` khớp `sub` trong JWT mới được đọc/ghi | Không tồn tại hoặc không thuộc user: `404 Not Found` (`RESOURCE_NOT_FOUND`) |
| 3 | Mỗi nhân vật (`player_characters`) có tối đa 1 vũ khí (`WEAPON`) và tối đa 1 giáp (`ARMOR`) ở trạng thái `isEquipped = true` | Vi phạm: `400 Bad Request` (`VALIDATION_INVALID_REQUEST`) |
| 4 | Không được lặp `itemId` trong cùng 1 request sync (`UNIQUE (player_character_id, item_id)`) | Vi phạm: `400 Bad Request` (`VALIDATION_INVALID_REQUEST`) |
| 5 | Khi sync: item mới được tạo kèm bản ghi phân nhánh (`player_weapons` / `player_armors` / `player_consumables`); item không còn trong danh sách bị xóa khỏi `player_items` (cascade bảng phụ) | Cập nhật đồng bộ DB và trả về trạng thái túi đồ mới nhất (`200 OK`) |

## 5. Validation nghiệp vụ

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| `items[].itemId` | Phải tồn tại trong bảng `items` và không trùng lặp trong danh sách | `VALIDATION_INVALID_REQUEST` |
| `items[].quantity` | Phải `> 0` | `VALIDATION_INVALID_REQUEST` |
| `items[].isEquipped` | Chỉ hợp lệ bằng `true` với item có `category` là `WEAPON` hoặc `ARMOR`; tối đa 1 `WEAPON` và 1 `ARMOR` được trang bị cùng lúc | `VALIDATION_INVALID_REQUEST` |

## 6. Cách FE xử lý lỗi

Chỉ liệt kê mã lỗi riêng của feature; mã nền xem `README.md` mục 7.1.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | Danh sách item không hợp lệ (trùng `itemId`, `quantity <= 0`, trang bị > 1 vũ khí/giáp, `itemId` không tồn tại) | Không cập nhật state thành công; ghi log lỗi để kiểm tra payload |
| `401` | `AUTH_UNAUTHENTICATED` | Token hết hạn hoặc thiếu | Gọi refresh token hoặc chuyển về màn hình đăng nhập |
| `404` | `RESOURCE_NOT_FOUND` | `playerSaveId` không tồn tại hoặc không thuộc user hiện tại | Hiển thị thông báo không tìm thấy bản lưu |

## 7. Ví dụ luồng

```text
Client → GET /api/player-saves/{playerSaveId}/inventory (Bearer token)
       ← 200 PlayerInventoryResponse (equippedWeaponItemId, items[])

Client → PUT /api/player-saves/{playerSaveId}/inventory (Bearer token, items[])
       ← 200 PlayerInventoryResponse (đã đồng bộ player_items + player_weapons.is_equipped)
```

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Có` (`GET` chỉ đọc; `PUT` đồng bộ trạng thái cuối cùng của túi đồ) |
| `Idempotency-Key` | `Không dùng` |
| Thời gian lưu key | Không áp dụng |
| Retry an toàn | An toàn khi retry do lỗi mạng / `500` / `503` |
| Rate limit | Mặc định theo hệ thống |

## 9. Version và migration

Sử dụng trực tiếp các bảng đã có trong `V1__init_schema.sql` (`player_saves`, `player_characters`, `player_items`, `player_weapons`, `player_armors`, `player_consumables`, `items`, `weapons`). Không cần thêm migration DB mới.
