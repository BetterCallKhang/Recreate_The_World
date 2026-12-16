# Unit Test - SaveSlots / Create & Get

## Thông tin

- Feature: `save-slots`
- Function: `me` (`GetCurrentSaveAsync`, `CreateOrUpdateSaveAsync`)
- Cấp độ: Unit
- Loại: Functional / Security
- Đối tượng kiểm thử: `SaveSlotService`, `CreateSaveSlotRequest`
- Tài liệu liên quan: `docs/dotnet/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử lấy save slot hiện tại của user (`GetCurrentSaveAsync`), tạo mới hoặc ghi đè save slot theo class (`CreateOrUpdateSaveAsync`), chuẩn hóa `ClassName`, mặc định `SaveName`, từ chối class không tồn tại (400).
- Kiểm thử validation `CreateSaveSlotRequest` (`ClassName` bắt buộc <=30 ký tự, `SlotIndex` trong `1..5`, `SaveName <= 100` ký tự).

## Môi trường và giả lập

- Test framework: xUnit
- Dependency giả lập/fake: `ISaveSlotRepository`, `TimeProvider` (fixed)

## Dữ liệu mẫu

- Seed nhân vật mẫu: `Warrior` (`Raito`, HP 200, MP 100, ATK 15, DEF 150), `Mage` (`Yuui`, HP 100, MP 200, ATK 25, DEF 60).

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-SAVE-SLOT-001 | Lấy save slot đang có map đủ chỉ số runtime và base | `PrimarySlot` tồn tại kèm `Character` | `userId` hợp lệ | Trả `SaveSlotResponse` khớp `Id`, `SlotIndex`, `ClassName`, `Level`, `CurrentHp`, `BaseHp`, `AttackSpeed` | Functional | P1 | Passed | `SaveSlotServiceTests.GetCurrentSaveAsync_ExistingSlot_ReturnsMappedResponse` |
| UT-SAVE-SLOT-002 | User chưa có save slot trả `null` | `PrimarySlot = null` | `userId` mới | Trả `null` | Functional | P1 | Passed | `SaveSlotServiceTests.GetCurrentSaveAsync_NoSlot_ReturnsNull` |
| UT-SAVE-SLOT-003 | Tạo save mới chuẩn hóa `ClassName` và đặt `SaveName` mặc định theo tên nhân vật | `MatchedCharacter = Raito (Warrior)`; `ExistingSlot = null` | `ClassName="  WARRIOR "`, `SlotIndex=1`, `SaveName="   "` | Query `"warrior"`; thêm slot mới `Level=1`, `SaveName="Raito"`, chỉ số khởi tạo khớp Raito; `SaveChangesAsync` gọi 1 lần | Functional | P1 | Passed | `SaveSlotServiceTests.CreateOrUpdateSaveAsync_NewSlotWithoutSaveName_CreatesSlotWithCharacterBaseStats` |
| UT-SAVE-SLOT-004 | Tạo save mới với `SaveName` tùy chọn sẽ trim khoảng trắng | `MatchedCharacter = Yuui (Mage)` | `ClassName="Mage"`, `SlotIndex=2`, `SaveName="  Slot Yuui  "` | Lưu `SaveName="Slot Yuui"`, `SlotIndex=2` | Functional | P1 | Passed | `SaveSlotServiceTests.CreateOrUpdateSaveAsync_NewSlotWithCustomSaveName_TrimsSaveName` |
| UT-SAVE-SLOT-005 | Ghi đè slot đã tồn tại cập nhật nhân vật mới và `UpdatedAt` | `ExistingSlot` slot 1 đang là Warrior; `MatchedCharacter = Mage` | `ClassName="Mage"`, `SlotIndex=1`, `SaveName="New Yuui Run"` | Không gọi `Add`; cập nhật `CharacterId`, reset `Level=1` & chỉ số theo Mage, cập nhật `UpdatedAt = Now` | Functional | P1 | Passed | `SaveSlotServiceTests.CreateOrUpdateSaveAsync_ExistingSlot_OverwritesCharacterAndUpdatesTimestamp` |
| UT-SAVE-SLOT-006 | `ClassName` không tồn tại ném 400 và không lưu DB | `MatchedCharacter = null` | `ClassName="Paladin"`, `SlotIndex=1` | Ném `ApiException(400, VALIDATION_INVALID_REQUEST)`; không gọi `Add`/`SaveChangesAsync` | Functional | P1 | Passed | `SaveSlotServiceTests.CreateOrUpdateSaveAsync_UnknownClassName_ThrowsValidationApiException` |
| UT-SAVE-SLOT-007 | Validation `CreateSaveSlotRequest` kiểm tra biên `ClassName`, `SlotIndex (1..5)`, `SaveName` | `Validator.TryValidateObject` | Slot `0/-1/6`, `ClassName=""`/31 ký tự, `SaveName` 101 ký tự | Case hợp lệ pass; case biên ngoài phạm vi trả lỗi đúng tên field | Functional | P1 | Passed | `CreateSaveSlotRequestTests` |

## Chi tiết case

### UT-SAVE-SLOT-003 - Tạo save slot mới

- Steps:
  1. Gọi `SaveSlotService.CreateOrUpdateSaveAsync(userId, request, CancellationToken.None)`.
- Expected:
  - Tạo mới 1 `SaveSlot` với `Level=1`, `CurrentHp=200`, `CurrentMana=100`, `SaveName="Raito"`.

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&FullyQualifiedName~SaveSlots"
```

## Ghi chú

- Lưu ý: `CreateSaveSlotRequest` hiện dùng `[Range(1, 5)]` theo migration `V3__add_save_slots_table.sql`, trong khi GDD v2.3 định nghĩa 3 slot hiển thị cho người chơi.
