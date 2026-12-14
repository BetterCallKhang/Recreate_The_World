using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class PlayerStateAndHybridResolverTests
    {
        [Test]
        public void ResolveBaseStats_FollowsHybridPriority_DbOverSoOverJsonOverFallback()
        {
            var dbRecord = new CharacterRecord
            {
                Name = "RaitoDB",
                Hp = 250,
                Mana = 110,
                Attack = 18,
                Defense = 160,
                Speed = 11,
                AttackSpeed = 1.70m,
                CriticalRate = 12m,
                CriticalDamage = 160m,
            };
            var soStats = new CharacterStats(200f, 100f, 15f, 150f, 1.65f, 10f, 0.10f, 1.50f);
            var jsonSnapshot = new CharacterSnapshotJson
            {
                hp = 180f,
                mana = 90f,
                attack = 12f,
                defense = 120f,
                moveSpeed = 9f,
                attackSpeed = 1.5f,
                criticalRate = 0.08f,
                criticalDamage = 1.5f,
            };

            CharacterStats fromDb = HybridCharacterStatsResolver.ResolveBaseStats(
                CharacterClass.Warrior,
                dbRecord,
                soStats,
                jsonSnapshot,
                out CharacterStatsSource src1
            );
            Assert.AreEqual(CharacterStatsSource.Database, src1);
            Assert.AreEqual(250f, fromDb.MaxHp);
            Assert.AreEqual(0.12f, fromDb.CritRate, 0.0001f);
            Assert.AreEqual(1.60f, fromDb.CritDamage, 0.0001f);

            CharacterStats fromSo = HybridCharacterStatsResolver.ResolveBaseStats(
                CharacterClass.Warrior,
                null,
                soStats,
                jsonSnapshot,
                out CharacterStatsSource src2
            );
            Assert.AreEqual(CharacterStatsSource.ScriptableObject, src2);
            Assert.AreEqual(200f, fromSo.MaxHp);

            CharacterStats fromJson = HybridCharacterStatsResolver.ResolveBaseStats(
                CharacterClass.Warrior,
                null,
                null,
                jsonSnapshot,
                out CharacterStatsSource src3
            );
            Assert.AreEqual(CharacterStatsSource.JsonCache, src3);
            Assert.AreEqual(180f, fromJson.MaxHp);

            CharacterStats fromFallback = HybridCharacterStatsResolver.ResolveBaseStats(
                CharacterClass.Mage,
                null,
                null,
                null,
                out CharacterStatsSource src4
            );
            Assert.AreEqual(CharacterStatsSource.FallbackDefault, src4);
            Assert.AreEqual(100f, fromFallback.MaxHp);
            Assert.AreEqual(200f, fromFallback.MaxMana);
        }

        [Test]
        public void PlayerState_MutatesRuntimeValues_WithoutAlteringBaseStats()
        {
            var baseStats = new CharacterStats(200f, 100f, 15f, 150f, 1.65f, 10f, 0.10f, 1.50f);
            var state = new PlayerState(
                "char_raito",
                "Raito",
                CharacterClass.Warrior,
                WeaponType.Sword,
                DamageCategory.Physical,
                baseStats,
                initialLevel: 1
            );

            Assert.AreEqual(200f, state.CurrentHp);
            Assert.AreEqual(WeaponType.Sword, state.WeaponType);
            Assert.AreEqual(DamageCategory.Physical, state.DamageCategory);

            state.TakeDamage(50f);
            Assert.AreEqual(150f, state.CurrentHp);
            Assert.AreEqual(200f, baseStats.MaxHp);

            state.Heal(20f);
            Assert.AreEqual(170f, state.CurrentHp);

            Assert.IsTrue(state.TryConsumeMana(30f));
            Assert.AreEqual(70f, state.CurrentMana);
            state.RegenerateMana(5f);
            Assert.AreEqual(80f, state.CurrentMana, 0.001f);

            state.SetLevel(2);
            Assert.AreEqual(2, state.Level);
            Assert.Greater(state.Stats.MaxHp, 200f);
            Assert.AreEqual(200f, baseStats.MaxHp);
        }
    }
}
