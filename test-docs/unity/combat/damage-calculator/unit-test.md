# Unit Test - Unity Combat / Damage Calculator

## Thông tin

- Feature: `combat`
- Function: `damage-calculator`
- Cấp độ: Unit (EditMode)
- Loại: Functional / Boundary / Regression
- Đối tượng kiểm thử: `DamageCalculator.CalculateDamage`, `DamageCalculator.GetElementalMultiplier`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử công thức sát thương 5 bước GDD v2.3 (`BaseOutput * Crit * DefMultiplier * ResMultiplier * ElementalMultiplier`), khắc chế 3 nguyên tố (`Fire > Ice > Water > Fire` x1.50 / x0.75 / x1.00), miễn nhiễm Boss (`targetRes >= 1.0 -> 0`), sát thương vật lý bỏ qua `elementalDmgPct`, và clamp an toàn các giá trị biên.

## Môi trường và giả lập

- Test framework: Unity Test Framework (NUnit - EditMode)
- Assembly: `Game.Tests.Core` (`Assets/Tests/Core/DamageCalculatorTests.cs`)

## Dữ liệu mẫu

- `baseAtk=50, weaponAtk=50, skillMultiplier=1.0, attackerLevel=10, targetDef=110` -> `DefMultiplier = 110 / (110 + 110) = 0.50`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-UNI-DMG-001 | Hệ số khắc chế 3 nguyên tố khớp tam giác Hỏa-Băng-Thủy và Physical/Neutral | Không có | 9 cặp nguyên tố (`Fire->Ice`, `Ice->Water`, `Water->Fire`, ngược lại, cùng hệ, `Physical`, `Neutral`) | Khắc chế `1.50`, bị khắc `0.75`, còn lại `1.00` | Functional | P1 | Automated | `DamageCalculatorTests.GetElementalMultiplier_AllMatchups_ReturnsExpectedMultiplier` |
| UT-UNI-DMG-002 | Đánh thường Physical không chí mạng áp dụng DEF và bỏ qua `elementalDmgPct` | `attackerLevel=10, targetDef=110` | `baseAtk=50, weaponAtk=50, elementalDmgPct=0.50, isCritical=false, Physical` | Trả đúng `50.0` | Functional | P1 | Automated | `DamageCalculatorTests.CalculateDamage_NonCritPhysical_AppliesDefDiminishingReturnsAndIgnoresElementalBonus` |
| UT-UNI-DMG-003 | Chí mạng nhân đúng `critDamageMultiplier` | Như trên | `isCritical=true, critDamageMultiplier=1.50` | Trả đúng `75.0` | Functional | P1 | Automated | `DamageCalculatorTests.CalculateDamage_CriticalStrike_MultipliesByCritDamageMultiplier` |
| UT-UNI-DMG-004 | Khắc chế nguyên tố kèm `elementalDmgPct` áp dụng đủ 5 bước | `attackerLevel=10, targetDef=110` | `Fire -> Ice`, `elementalDmgPct=0.20`, `base+weapon=100` | `100 * 1.20 * 1.0 * 0.50 * 1.0 * 1.50 = 90.0` | Functional | P1 | Automated | `DamageCalculatorTests.CalculateDamage_ElementalAdvantageWithBonus_AppliesAllFiveFormulaSteps` |
| UT-UNI-DMG-005 | Kháng nguyên tố dương (`0.25`) giảm ST và âm (`-0.40`) tăng ST | `targetDef=0, baseAtk=100` | `targetRes=0.25` và `targetRes=-0.40` | Dương trả `75.0` (`1 - 0.25`); âm trả `120.0` (`1 - (-0.40/2)`) | Boundary | P1 | Automated | `DamageCalculatorTests.CalculateDamage_PositiveAndNegativeResistance_ScalesAccurately` |
| UT-UNI-DMG-006 | Boss miễn nhiễm (`targetRes >= 1.0`) luôn trả `0` | Mọi chỉ số tấn công cao | `targetRes=1.0` và `targetRes=1.5` | Trả đúng `0.0` | Boundary | P1 | Automated | `DamageCalculatorTests.CalculateDamage_BossElementImmunity_ReturnsZero` |
| UT-UNI-DMG-007 | Biên `critDamageMultiplier < 1.0` và `armorPenPct > 1.0` clamp an toàn | `baseAtk=100, targetDef=100` | `critDamageMultiplier=0.50, armorPenPct=1.50` | Crit clamp về `1.0`, DEF hiệu dụng clamp về `0` -> trả `100.0` | Boundary | P1 | Automated | `DamageCalculatorTests.CalculateDamage_CritMultiplierBelowOneAndExcessArmorPen_ClampsSafely` |
| UT-UNI-DMG-008 | Sát thương gốc bằng `0` trả về `0` không NaN | Không có | `baseAtk=0, weaponAtk=0` | Trả `0.0` | Boundary | P2 | Automated | `DamageCalculatorTests.CalculateDamage_ZeroAttack_ReturnsZero` |

## Chi tiết case

### UT-UNI-DMG-001..008 - Kiểm thử công thức sát thương

- Steps:
  1. Mở Unity Test Runner -> tab `EditMode`.
  2. Chạy `DamageCalculatorTests`.
- Expected:
  - Tất cả 17 test case (gồm 9 `[TestCase]` nguyên tố + 8 test công thức) đều xanh.

## Lệnh chạy

```text
Unity Editor -> Window -> General -> Test Runner -> EditMode -> Run Selected (DamageCalculatorTests)
```

## Ghi chú

- Khớp trực tiếp `UT08_CalculateDamage` và `UT14_ElementMulti` trong `Report5_Unit Test.xlsx`.
