# Lấy danh sách item và chi tiết chỉ số vũ khí

> Design note nghiệp vụ, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong code (Swagger UI tại `/swagger`).
> Dòng `Endpoint` trong Metadata chỉ để tham chiếu; code là nguồn sự thật, không chép schema/response vào đây.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Tra cứu danh mục item và chỉ số vũ khí phục vụ tính sát thương (Hybrid DB > Fallback) |
| Operation ID | `listItems`, `getItemWeapon` |
| Endpoint | `GET /api/items`, `GET /api/items/{itemId}/weapon` |
| Module / domain | `ITEMS` |
| Owner FE | Unity Client |
| Owner BE | Backend API |
| Ticket / issue | `feat/player-vfx` |
| Người review | FE, BE |
| Ngày chốt | `2026-12-26` |
| Liên quan | `getMySaveSlot`, `createMySaveSlot` |

## 2. Mục đích và use case

Cung cấp dữ liệu master vũ khí từ PostgreSQL (`items` + `weapons`) theo đúng bảng cân bằng GDD v2.3 Mục 22.1 để Unity client nạp `attackBonus`, `attackRange`, `criticalRateBonus`, `criticalDamageBonus`, `attackSpeedBonus` vào `WeaponSession` và truyền xuống `MeleeWeaponHitbox` (Single-player và Co-op Online Host-Authoritative).

Use case:

1. Khi nhân vật khởi tạo trong `SampleScene`, `PlayerAttack` kiểm tra `WeaponSession`.
2. Nếu chưa có dữ liệu từ DB, client gọi `getItemWeapon` với `itemId` của vũ khí khởi đầu theo class (ví dụ Raito / Warrior: `30000000-0000-0000-0000-000000000001` — Kiếm Sắt Lính Mới).
3. Client lưu kết quả vào `WeaponSession`, đồng bộ sang `NetworkPlayerSync` (khi chơi Co-op Online) và nạp vào `MeleeWeaponHitbox` khi vung kiếm.
4. Nếu mất mạng / server không phản hồi, client fallback về thông số GDD v2.3 trong `WeaponRecord.GetStarterFallback`.

Ngoài phạm vi: không gọi REST API trên từng nhát chém real-time; tính sát thương mỗi frame/hit diễn ra cục bộ (Single-player) hoặc trên Host (Co-op Online) bằng `DamageCalculator`.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `listItems` | Liệt kê danh sách item, hỗ trợ lọc theo `category` (ví dụ `WEAPON`) và `rarity` |
| `getItemWeapon` | Lấy chi tiết chỉ số vũ khí theo `itemId` từ bảng `weapons` JOIN `items` |

Không chép schema ở đây. Chi tiết field xem Swagger UI (`/swagger`).

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Cả hai endpoint đều là dữ liệu master `Public` (không yêu cầu JWT) | Trả `200 OK` cho mọi client/web |
| 2 | `getItemWeapon` tra cứu `weapons` theo `item_id` kèm `items` | Tồn tại: trả `200 OK` với đầy đủ chỉ số. Không tồn tại: trả `404 Not Found` (`RESOURCE_NOT_FOUND`) |
| 3 | `listItems` lọc `category` không phân biệt hoa thường (`WEAPON`, `ARMOR`, `CONSUMABLE`, `MATERIAL`, `QUEST_ITEM`) | Trả danh sách đã sắp xếp theo tên |

Ghi chú:

- Thao tác chỉ đọc (`AsNoTracking`), không có side effect lên dữ liệu DB.

## 5. Validation nghiệp vụ

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| `itemId` | Phải là UUID tồn tại trong bảng `weapons.item_id` | `RESOURCE_NOT_FOUND` |

## 6. Cách FE xử lý lỗi

Chỉ liệt kê mã lỗi riêng của feature; mã nền xem `README.md` mục 7.1.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `404` | `RESOURCE_NOT_FOUND` | Không tìm thấy vũ khí theo `itemId` | Ghi log cảnh báo và dùng fallback GDD v2.3 (`WeaponRecord.GetStarterFallback`) |
| `500` | `INTERNAL_ERROR` | Lỗi server | Dùng fallback GDD v2.3 để không chặn gameplay, ghi log kèm `traceId` |

## 7. Ví dụ luồng

```text
Client → GET /api/items/30000000-0000-0000-0000-000000000001/weapon
       ← 200 WeaponDetailResponse (attackBonus = 10, attackRange = 1.60, rarity = "COMMON")
       → lưu vào WeaponSession → đồng bộ NetworkPlayerSync (Co-op)
       → mỗi nhát chém: Host bật MeleeWeaponHitbox → DamageCalculator.CalculateDamage(...)
```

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
| Thêm operation `listItems`, `getItemWeapon` | Tương thích ngược | Tăng `MINOR` |
| Thêm field tùy chọn vào response (ví dụ `iconUrl`, `elementType`) | Tương thích ngược | Tăng `MINOR` |
