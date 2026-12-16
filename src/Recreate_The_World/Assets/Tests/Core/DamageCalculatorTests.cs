using Game.Core.Common.Enums;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    [TestFixture]
    [Category("Unit")]
    public sealed class DamageCalculatorTests
    {
        [TestCase(ElementType.Fire, ElementType.Ice, 1.50f)]
        [TestCase(ElementType.Ice, ElementType.Water, 1.50f)]
        [TestCase(ElementType.Water, ElementType.Fire, 1.50f)]
        [TestCase(ElementType.Ice, ElementType.Fire, 0.75f)]
        [TestCase(ElementType.Water, ElementType.Ice, 0.75f)]
        [TestCase(ElementType.Fire, ElementType.Water, 0.75f)]
        [TestCase(ElementType.Fire, ElementType.Fire, 1.00f)]
        [TestCase(ElementType.Physical, ElementType.Ice, 1.00f)]
        [TestCase(ElementType.Neutral, ElementType.Fire, 1.00f)]
        public void GetElementalMultiplier_AllMatchups_ReturnsExpectedMultiplier(
            ElementType attacker,
            ElementType defender,
            float expected
        )
        {
            float actual = DamageCalculator.GetElementalMultiplier(attacker, defender);

            Assert.AreEqual(expected, actual, 0.001f);
        }

        [Test]
        public void CalculateDamage_NonCritPhysical_AppliesDefDiminishingReturnsAndIgnoresElementalBonus()
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 50f,
                weaponAtk: 50f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0.50f,
                isCritical: false,
                critDamageMultiplier: 1.50f,
                attackerLevel: 10,
                targetDef: 110f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Physical,
                defenderElement: ElementType.Neutral
            );

            Assert.AreEqual(50f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_CriticalStrike_MultipliesByCritDamageMultiplier()
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 50f,
                weaponAtk: 50f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: true,
                critDamageMultiplier: 1.50f,
                attackerLevel: 10,
                targetDef: 110f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Physical,
                defenderElement: ElementType.Neutral
            );

            Assert.AreEqual(75f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_ElementalAdvantageWithBonus_AppliesAllFiveFormulaSteps()
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 50f,
                weaponAtk: 50f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0.20f,
                isCritical: false,
                critDamageMultiplier: 1.50f,
                attackerLevel: 10,
                targetDef: 110f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Fire,
                defenderElement: ElementType.Ice
            );

            Assert.AreEqual(90f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_PositiveAndNegativeResistance_ScalesAccurately()
        {
            float resisted = DamageCalculator.CalculateDamage(
                baseAtk: 100f,
                weaponAtk: 0f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: false,
                critDamageMultiplier: 1.50f,
                attackerLevel: 10,
                targetDef: 0f,
                armorPenPct: 0f,
                targetRes: 0.25f,
                attackerElement: ElementType.Fire,
                defenderElement: ElementType.Neutral
            );
            float weak = DamageCalculator.CalculateDamage(
                baseAtk: 100f,
                weaponAtk: 0f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: false,
                critDamageMultiplier: 1.50f,
                attackerLevel: 10,
                targetDef: 0f,
                armorPenPct: 0f,
                targetRes: -0.40f,
                attackerElement: ElementType.Fire,
                defenderElement: ElementType.Neutral
            );

            Assert.AreEqual(75f, resisted, 0.001f);
            Assert.AreEqual(120f, weak, 0.001f);
        }

        [TestCase(1.0f)]
        [TestCase(1.5f)]
        public void CalculateDamage_BossElementImmunity_ReturnsZero(float targetRes)
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 200f,
                weaponAtk: 100f,
                bonusAtkPct: 0.50f,
                skillMultiplier: 2.0f,
                elementalDmgPct: 0.50f,
                isCritical: true,
                critDamageMultiplier: 2.0f,
                attackerLevel: 30,
                targetDef: 0f,
                armorPenPct: 1.0f,
                targetRes: targetRes,
                attackerElement: ElementType.Fire,
                defenderElement: ElementType.Fire
            );

            Assert.AreEqual(0f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_CritMultiplierBelowOneAndExcessArmorPen_ClampsSafely()
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 100f,
                weaponAtk: 0f,
                bonusAtkPct: 0f,
                skillMultiplier: 1.0f,
                elementalDmgPct: 0f,
                isCritical: true,
                critDamageMultiplier: 0.50f,
                attackerLevel: 10,
                targetDef: 100f,
                armorPenPct: 1.50f,
                targetRes: 0f,
                attackerElement: ElementType.Physical,
                defenderElement: ElementType.Neutral
            );

            Assert.AreEqual(100f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_ZeroAttack_ReturnsZero()
        {
            float damage = DamageCalculator.CalculateDamage(
                baseAtk: 0f,
                weaponAtk: 0f,
                bonusAtkPct: 0.25f,
                skillMultiplier: 1.5f,
                elementalDmgPct: 0.2f,
                isCritical: true,
                critDamageMultiplier: 2.0f,
                attackerLevel: 10,
                targetDef: 50f,
                armorPenPct: 0f,
                targetRes: 0f,
                attackerElement: ElementType.Fire,
                defenderElement: ElementType.Ice
            );

            Assert.AreEqual(0f, damage, 0.001f);
        }
    }
}
