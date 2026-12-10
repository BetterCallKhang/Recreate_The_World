using System;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Services
{
    /// <summary>
    /// Chuyển đổi dữ liệu từ bảng characters (DB V2) sang CharacterStats và tính tăng trưởng Level 1..30.
    /// Ưu tiên dữ liệu từ Database; chỉ dùng fallback mặc định khi chưa có dữ liệu DB.
    /// </summary>
    public static class CharacterStatsCalculator
    {
        public const int MinLevel = 1;
        public const int MaxLevel = 30;
        public const float NaturalManaRegenPerSecond = 2f;

        /// <summary>
        /// Chuyển bản ghi từ bảng characters (DB V2) sang bộ chỉ số gốc CharacterStats.
        /// Tự động chuẩn hóa critical_rate (0..100 -> 0..1) và critical_damage (150 -> 1.5).
        /// </summary>
        public static CharacterStats FromDatabase(CharacterRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            float rawCritRate = (float)record.CriticalRate;
            float normalizedCritRate = rawCritRate > 1f ? rawCritRate / 100f : rawCritRate;

            float rawCritDamage = (float)record.CriticalDamage;
            float normalizedCritDamage = rawCritDamage > 10f ? rawCritDamage / 100f : rawCritDamage;

            return new CharacterStats(
                maxHp: Math.Max(0, record.Hp),
                maxMana: Math.Max(0, record.Mana),
                baseAtk: Math.Max(0, record.Attack),
                baseDef: Math.Max(0, record.Defense),
                attackSpeed: Math.Max(0.01f, (float)record.AttackSpeed),
                moveSpeed: Math.Max(0, record.Speed),
                critRate: Math.Clamp(normalizedCritRate, 0f, 1f),
                critDamage: Math.Max(1f, normalizedCritDamage)
            );
        }

        /// <summary>
        /// Tính chỉ số nhân vật tại Level bất kỳ (1..30) dựa trên dữ liệu gốc lấy từ Database.
        /// </summary>
        public static CharacterStats CalculateStatsAtLevel(CharacterRecord baseRecord, int level)
        {
            CharacterStats baseStats = FromDatabase(baseRecord);
            return CalculateStatsAtLevel(baseStats, level);
        }

        /// <summary>
        /// Tính chỉ số nhân vật tại Level bất kỳ (1..30) từ một bộ chỉ số gốc.
        /// </summary>
        public static CharacterStats CalculateStatsAtLevel(CharacterStats baseStats, int level)
        {
            int clampedLevel = Math.Clamp(level, MinLevel, MaxLevel);
            int delta = clampedLevel - 1;

            return new CharacterStats(
                maxHp: baseStats.MaxHp * (1f + 0.08f * delta),
                maxMana: baseStats.MaxMana + 5f * delta,
                baseAtk: baseStats.BaseAtk * (1f + 0.06f * delta),
                baseDef: baseStats.BaseDef * (1f + 0.05f * delta),
                attackSpeed: baseStats.AttackSpeed,
                moveSpeed: baseStats.MoveSpeed,
                critRate: baseStats.CritRate,
                critDamage: baseStats.CritDamage
            );
        }

        /// <summary>
        /// Fallback chỉ số gốc ở Level 1 theo Class khi chưa tải được dữ liệu từ Database.
        /// </summary>
        public static CharacterStats GetFallbackBaseStats(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Warrior => new CharacterStats(
                    200f,
                    100f,
                    15f,
                    150f,
                    1.65f,
                    10f,
                    0.10f,
                    1.50f
                ),
                CharacterClass.Archer => new CharacterStats(
                    120f,
                    120f,
                    20f,
                    70f,
                    1.50f,
                    9f,
                    0.05f,
                    1.50f
                ),
                CharacterClass.Mage => new CharacterStats(
                    100f,
                    200f,
                    25f,
                    60f,
                    0.50f,
                    8f,
                    0.00f,
                    1.50f
                ),
                _ => new CharacterStats(200f, 100f, 15f, 150f, 1.65f, 10f, 0.10f, 1.50f),
            };
        }
    }
}
