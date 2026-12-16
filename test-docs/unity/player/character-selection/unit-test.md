# Unit Test - Unity Player / Character Selection

## Thông tin

- Feature: `player`
- Function: `character-selection`
- Cấp độ: Unit (EditMode)
- Loại: Functional / Regression
- Đối tượng kiểm thử: `CharacterStatsCalculator`, `CharacterSelectionSession`, `HybridCharacterStatsResolver`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử chỉ số gốc Lv1 fallback cho 3 class (`Warrior`, `Archer`, `Mage`), chuẩn hóa chỉ số crit từ DB (`FromDatabase`), clamp giá trị âm/biên level `1..30` (`CalculateStatsAtLevel`), lưu trạng thái class đang chọn (`CharacterSelectionSession`) và thứ tự ưu tiên Hybrid (`DB > SO > JSON > Fallback`).

## Môi trường và giả lập

- Test framework: Unity Test Framework (NUnit - EditMode)
- Assembly: `Game.Tests.Core` (`CharacterStatsCalculatorTests.cs`, `CharacterSelectionSessionTests.cs`, `PlayerStateAndHybridResolverTests.cs`)

## Dữ liệu mẫu

- Warrior (Raito): `HP=200, MP=100, ATK=15, DEF=150, ASPD=1.65, SPD=10, Crit=0.10, CritDmg=1.50`
- Archer (Zakor): `HP=120, MP=120, ATK=20, DEF=70, ASPD=1.50, SPD=9, Crit=0.05, CritDmg=1.50`
- Mage (Yuui): `HP=100, MP=200, ATK=25, DEF=60, ASPD=0.50, SPD=8, Crit=0.00, CritDmg=1.50`

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-UNI-CS-001 | Chỉ số fallback Warrior khớp GDD v2.3 | Không có | `CharacterClass.Warrior` | `200/100/15/150`, `ASPD=1.65`, `SPD=10`, `Crit=0.10`, `CritDmg=1.50` | Functional | P1 | Automated | `CharacterStatsCalculatorTests.GetFallbackBaseStats_Warrior_MatchesGddBaseStats` |
| UT-UNI-CS-002 | Chỉ số fallback Archer khớp GDD v2.3 | Không có | `CharacterClass.Archer` | `120/120/20/70`, `ASPD=1.50`, `SPD=9`, `Crit=0.05`, `CritDmg=1.50` | Functional | P1 | Automated | `CharacterStatsCalculatorTests.GetFallbackBaseStats_Archer_MatchesGddBaseStats` |
| UT-UNI-CS-003 | Chỉ số fallback Mage khớp GDD v2.3 | Không có | `CharacterClass.Mage` | `100/200/25/60`, `ASPD=0.50`, `SPD=8`, `Crit=0.00`, `CritDmg=1.50` | Functional | P1 | Automated | `CharacterStatsCalculatorTests.GetFallbackBaseStats_Mage_MatchesGddBaseStats` |
| UT-UNI-CS-004 | Giá trị enum ngoài phạm vi fallback an toàn về Warrior | Không có | `(CharacterClass)99`, `(CharacterClass)(-1)` | Trả chỉ số Warrior, không ném ngoại lệ | Regression | P2 | Automated | `CharacterStatsCalculatorTests.GetFallbackBaseStats_InvalidEnumValue_FallsBackToWarriorSafely` |
| UT-UNI-CS-005 | `FromDatabase` chuẩn hóa `CriticalRate`/`CriticalDamage`, clamp số âm và ném `ArgumentNullException` khi `null` | `CharacterRecord` mẫu | `CritRate=10, CritDmg=150`; record giá trị âm; `record=null` | Chuẩn hóa về `0.10 / 1.50`; clamp `HP>=0, ASPD>=0.01, Crit in [0..1]`; `null` ném `ArgumentNullException` | Functional | P1 | Automated | `CharacterStatsCalculatorTests.FromDatabase_*` |
| UT-UNI-CS-006 | `CalculateStatsAtLevel` clamp biên `Lv <= 0 -> 1` và `Lv > 30 -> 30` | `Warrior` base stats | `level = 0, 1, 30, 99` | `lv0 == lv1`; `lv99 == lv30`; tăng trưởng đúng công thức HP +8%/lv, MP +5/lv | Functional | P1 | Automated | `CharacterStatsCalculatorTests.CalculateStatsAtLevel_LevelBoundaries_ClampsBetweenMinAndMaxLevel` |
| UT-UNI-CS-007 | `CharacterSelectionSession` giữ class mặc định, cập nhật khi chọn và reset về Warrior | `CharacterSelectionSession.Clear()` | Mặc định -> chọn Mage -> `Clear()` | Mặc định Warrior; sau chọn khớp `GameManager`; sau `Clear()` về Warrior | Functional | P1 | Automated | `CharacterSelectionSessionTests` |
| UT-UNI-CS-008 | `HybridCharacterStatsResolver` ưu tiên `DB > SO > JSON > Fallback` | Snapshot giả lập | Đủ 4 nguồn -> bỏ dần từng nguồn | Chọn đúng nguồn ưu tiên cao nhất hiện có | Functional | P1 | Automated | `PlayerStateAndHybridResolverTests.ResolveBaseStats_FollowsHybridPriority_DbOverSoOverJsonOverFallback` |

## Chi tiết case

### UT-UNI-CS-001 - Kiểm tra chỉ số gốc 3 Class

- Steps:
  1. Mở Unity Test Runner -> tab `EditMode`.
  2. Chạy `CharacterStatsCalculatorTests`, `CharacterSelectionSessionTests`, `PlayerStateAndHybridResolverTests`.
- Expected:
  - Toàn bộ test đạt xanh.

## Lệnh chạy

```text
Unity Editor -> Window -> General -> Test Runner -> EditMode -> Run Selected (CharacterStatsCalculatorTests)
```

## Ghi chú

- Khớp trực tiếp `UT07_CharStatsFallback` trong `Report5_Unit Test.xlsx`.
