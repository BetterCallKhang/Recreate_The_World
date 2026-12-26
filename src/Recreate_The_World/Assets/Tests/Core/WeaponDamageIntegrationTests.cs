using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    [TestFixture]
    public sealed class WeaponDamageIntegrationTests
    {
        [Test]
        public void StarterWarriorWeapon_MatchesGddV23Stats()
        {
            WeaponRecord sword = WeaponRecord.GetStarterFallback(CharacterClass.Warrior);

            Assert.AreEqual("Kiếm Sắt Lính Mới", sword.Name);
            Assert.AreEqual("COMMON", sword.Rarity);
            Assert.AreEqual(1, sword.RequiredLevel);
            Assert.AreEqual(10f, sword.AttackBonus, 0.001f);
            Assert.AreEqual(0f, sword.AttackRange, 0.001f);
            Assert.AreEqual(100, sword.BuyPrice);
            Assert.AreEqual(30, sword.SellPrice);
        }

        [Test]
        public void RaitoLevel1_WithStarterSword_AgainstPyroSlime_MatchesMasterDamageFormula()
        {
            // Raito Lv 1: BaseATK = 15, Kiếm Sắt Lính Mới: WeaponATK = +10 -> BaseOutput = 25.
            // Slime Hỏa (Ch1): DEF = 5, Element = Fire.
            CharacterStats raitoStats = CharacterStatsCalculator.GetFallbackBaseStats(
                CharacterClass.Warrior
            );
            WeaponRecord sword = WeaponRecord.GetStarterFallback(CharacterClass.Warrior);

            float normalDamage = DamageCalculator.CalculateDamage(
                baseAtk: raitoStats.BaseAtk,
                weaponAtk: sword.AttackBonus,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: false,
                critDamageMultiplier: raitoStats.CritDamage,
                attackerLevel: 1,
                targetDef: 5f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Physical,
                defenderElement: ElementType.Fire
            );

            float expectedNormal = 25f * (101f / 106f);
            Assert.AreEqual(expectedNormal, normalDamage, 0.001f);

            float critDamage = DamageCalculator.CalculateDamage(
                baseAtk: raitoStats.BaseAtk,
                weaponAtk: sword.AttackBonus,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: true,
                critDamageMultiplier: raitoStats.CritDamage,
                attackerLevel: 1,
                targetDef: 5f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Physical,
                defenderElement: ElementType.Fire
            );

            Assert.AreEqual(expectedNormal * 1.5f, critDamage, 0.001f);
        }
    }
}
