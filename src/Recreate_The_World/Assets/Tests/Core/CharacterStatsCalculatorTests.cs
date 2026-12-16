using System;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    [TestFixture]
    [Category("Unit")]
    public sealed class CharacterStatsCalculatorTests
    {
        [Test]
        public void GetFallbackBaseStats_Warrior_MatchesGddBaseStats()
        {
            CharacterStats stats = CharacterStatsCalculator.GetFallbackBaseStats(
                CharacterClass.Warrior
            );

            Assert.AreEqual(200f, stats.MaxHp, 0.001f);
            Assert.AreEqual(100f, stats.MaxMana, 0.001f);
            Assert.AreEqual(15f, stats.BaseAtk, 0.001f);
            Assert.AreEqual(150f, stats.BaseDef, 0.001f);
            Assert.AreEqual(1.65f, stats.AttackSpeed, 0.001f);
            Assert.AreEqual(10f, stats.MoveSpeed, 0.001f);
            Assert.AreEqual(0.10f, stats.CritRate, 0.001f);
            Assert.AreEqual(1.50f, stats.CritDamage, 0.001f);
        }

        [Test]
        public void GetFallbackBaseStats_Archer_MatchesGddBaseStats()
        {
            CharacterStats stats = CharacterStatsCalculator.GetFallbackBaseStats(
                CharacterClass.Archer
            );

            Assert.AreEqual(120f, stats.MaxHp, 0.001f);
            Assert.AreEqual(120f, stats.MaxMana, 0.001f);
            Assert.AreEqual(20f, stats.BaseAtk, 0.001f);
            Assert.AreEqual(70f, stats.BaseDef, 0.001f);
            Assert.AreEqual(1.50f, stats.AttackSpeed, 0.001f);
            Assert.AreEqual(9f, stats.MoveSpeed, 0.001f);
            Assert.AreEqual(0.05f, stats.CritRate, 0.001f);
            Assert.AreEqual(1.50f, stats.CritDamage, 0.001f);
        }

        [Test]
        public void GetFallbackBaseStats_Mage_MatchesGddBaseStats()
        {
            CharacterStats stats = CharacterStatsCalculator.GetFallbackBaseStats(
                CharacterClass.Mage
            );

            Assert.AreEqual(100f, stats.MaxHp, 0.001f);
            Assert.AreEqual(200f, stats.MaxMana, 0.001f);
            Assert.AreEqual(25f, stats.BaseAtk, 0.001f);
            Assert.AreEqual(60f, stats.BaseDef, 0.001f);
            Assert.AreEqual(0.50f, stats.AttackSpeed, 0.001f);
            Assert.AreEqual(8f, stats.MoveSpeed, 0.001f);
            Assert.AreEqual(0.00f, stats.CritRate, 0.001f);
            Assert.AreEqual(1.50f, stats.CritDamage, 0.001f);
        }

        [TestCase(99)]
        [TestCase(-1)]
        public void GetFallbackBaseStats_InvalidEnumValue_FallsBackToWarriorSafely(int rawEnum)
        {
            CharacterStats fallback = CharacterStatsCalculator.GetFallbackBaseStats(
                (CharacterClass)rawEnum
            );

            Assert.AreEqual(200f, fallback.MaxHp, 0.001f);
            Assert.AreEqual(100f, fallback.MaxMana, 0.001f);
            Assert.AreEqual(15f, fallback.BaseAtk, 0.001f);
            Assert.AreEqual(150f, fallback.BaseDef, 0.001f);
        }

        [Test]
        public void FromDatabase_PercentageCritValues_NormalizesToDecimalFractions()
        {
            var record = new CharacterRecord
            {
                Hp = 200,
                Mana = 100,
                Attack = 15,
                Defense = 150,
                AttackSpeed = 1.65m,
                Speed = 10,
                CriticalRate = 10m,
                CriticalDamage = 150m,
            };

            CharacterStats stats = CharacterStatsCalculator.FromDatabase(record);

            Assert.AreEqual(0.10f, stats.CritRate, 0.001f);
            Assert.AreEqual(1.50f, stats.CritDamage, 0.001f);
        }

        [Test]
        public void FromDatabase_NegativeOrOutOfRangeValues_ClampsSafely()
        {
            var record = new CharacterRecord
            {
                Hp = -10,
                Mana = -5,
                Attack = -1,
                Defense = -20,
                AttackSpeed = 0m,
                Speed = -3,
                CriticalRate = 150m,
                CriticalDamage = 0.5m,
            };

            CharacterStats stats = CharacterStatsCalculator.FromDatabase(record);

            Assert.AreEqual(0f, stats.MaxHp, 0.001f);
            Assert.AreEqual(0f, stats.MaxMana, 0.001f);
            Assert.AreEqual(0f, stats.BaseAtk, 0.001f);
            Assert.AreEqual(0f, stats.BaseDef, 0.001f);
            Assert.AreEqual(0.01f, stats.AttackSpeed, 0.001f);
            Assert.AreEqual(0f, stats.MoveSpeed, 0.001f);
            Assert.AreEqual(1.0f, stats.CritRate, 0.001f);
            Assert.AreEqual(1.0f, stats.CritDamage, 0.001f);
        }

        [Test]
        public void FromDatabase_NullRecord_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => CharacterStatsCalculator.FromDatabase(null));
        }

        [Test]
        public void CalculateStatsAtLevel_LevelBoundaries_ClampsBetweenMinAndMaxLevel()
        {
            CharacterStats baseStats = CharacterStatsCalculator.GetFallbackBaseStats(
                CharacterClass.Warrior
            );

            CharacterStats lv1 = CharacterStatsCalculator.CalculateStatsAtLevel(baseStats, 1);
            CharacterStats lv0 = CharacterStatsCalculator.CalculateStatsAtLevel(baseStats, 0);
            CharacterStats lv30 = CharacterStatsCalculator.CalculateStatsAtLevel(baseStats, 30);
            CharacterStats lv99 = CharacterStatsCalculator.CalculateStatsAtLevel(baseStats, 99);

            Assert.AreEqual(200f, lv1.MaxHp, 0.001f);
            Assert.AreEqual(lv1.MaxHp, lv0.MaxHp, 0.001f);
            Assert.AreEqual(200f * (1f + 0.08f * 29), lv30.MaxHp, 0.001f);
            Assert.AreEqual(100f + 5f * 29, lv30.MaxMana, 0.001f);
            Assert.AreEqual(lv30.MaxHp, lv99.MaxHp, 0.001f);
            Assert.AreEqual(lv30.BaseAtk, lv99.BaseAtk, 0.001f);
        }
    }
}
