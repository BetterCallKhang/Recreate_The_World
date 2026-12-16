# Integration Test - SaveSlots / Create & Get

## Thông tin

- Feature: `save-slots`
- Function: `me` (`GET /api/save-slots/me`, `POST /api/save-slots/me`)
- Cấp độ: Integration
- Loại: Functional / Security
- Đối tượng kiểm thử: `SaveSlotsController` + JWT Bearer Auth + `SaveSlotService` + PostgreSQL (`characters`, `save_slots`)
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-integration-test.md`

## Phạm vi

- Kiểm thử xác thực `[Authorize]`, trả 404 khi chưa có nhân vật, tạo mới/ghi đè save slot với bảng `characters` đã seed (`V4__seed_default_characters.sql`), và cô lập dữ liệu giữa TK1 và TK2.

## Môi trường

- `WebApplicationFactory<Program>` + `PostgresFixture` (`postgres:16-alpine` với migrations `V1..V4`).

## Dữ liệu mẫu

```json
{
  "className": "Warrior",
  "slotIndex": 1,
  "saveName": "Raito Run"
}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-SAVE-SLOT-001 | Gọi `GET /api/save-slots/me` không có JWT trả 401 | API đang chạy | `GET /api/save-slots/me` không có header `Authorization` | HTTP 401 Unauthorized | Không lộ dữ liệu | P1 | Passed | `SaveSlotsEndpointTests.GetMySave_WithoutToken_ReturnsUnauthorized` |
| IT-SAVE-SLOT-002 | Tài khoản mới chưa chọn nhân vật trả 404 ProblemDetails | User vừa đăng ký thành công | `GET /api/save-slots/me` kèm Bearer token | HTTP 404; `application/problem+json`; `code="RESOURCE_NOT_FOUND"` | Không tự tạo slot rác | P1 | Passed | `SaveSlotsEndpointTests.GetMySave_NewAccountWithoutSlot_ReturnsNotFoundProblem` |
| IT-SAVE-SLOT-003 | Tạo, đọc và ghi đè save slot tách biệt tuyệt đối giữa TK1 và TK2 | Đã đăng ký TK1 và TK2; bảng `characters` có sẵn 3 class | TK1 tạo Warrior, TK2 tạo Mage -> GET lại của từng người -> TK1 ghi đè thành Archer | HTTP 201 khi tạo/ghi đè; HTTP 200 khi GET đúng class và chỉ số base từng tài khoản (`200 / 100 / 120 HP`) | DB lưu riêng theo `user_id`, TK1 và TK2 không ghi đè nhau | P1 | Passed | `SaveSlotsEndpointTests.CreateAndGetMySave_MultiAccountIsolationAndOverwrite_WorksCorrectly` |
| IT-SAVE-SLOT-004 | Gửi `className` không tồn tại trả 400 ProblemDetails | User đã đăng nhập | `POST /api/save-slots/me` với `className="Paladin"` | HTTP 400; `application/problem+json`; `code="VALIDATION_INVALID_REQUEST"` | Không lưu dòng mới vào `save_slots` | P1 | Passed | `SaveSlotsEndpointTests.CreateMySave_UnknownClassName_ReturnsBadRequestProblem` |

## Chi tiết case

### IT-SAVE-SLOT-003 - Cô lập đa tài khoản và ghi đè slot

- Steps:
  1. Đăng ký TK1 và TK2 lấy Bearer token.
  2. TK1 gọi `POST /api/save-slots/me` (`Warrior`), TK2 gọi `POST /api/save-slots/me` (`Mage`).
  3. Gọi `GET /api/save-slots/me` cho cả 2 và xác minh chỉ số.
  4. TK1 gọi `POST /api/save-slots/me` ghi đè slot 1 thành `Archer`.
- Expected:
  - Mỗi tài khoản nhận đúng dữ liệu của riêng mình; ghi đè trả `Archer` (`baseHp=120`).

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~SaveSlotsEndpointTests"
```

## Ghi chú

- Yêu cầu Docker Desktop đang chạy.
