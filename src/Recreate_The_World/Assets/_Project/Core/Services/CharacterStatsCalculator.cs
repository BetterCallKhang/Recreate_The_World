using System;

namespace Game.Core.Services
{
    /// 3 Class nhân vật chính
    public enum CharacterClass
    {
        Warrior = 0, // Raito
        Archer = 1, // Yuui
        Mage = 2, // Zakor
    }

    /// Bộ chỉ số nhân vật tại một cấp độ cụ thể.
    public readonly struct CharacterStats
    {
        public float MaxHp { get; }
        public float MaxMana { get; }
        public float BaseAtk { get; }
        public float BaseDef { get; }
        public float AttackSpeed { get; }
        public float MoveSpeed { get; }
        public float CritRate { get; }
        public float CritDamage { get; }

        public CharacterStats(
            float maxHp,
            float maxMana,
            float baseAtk,
            float baseDef,
            float attackSpeed,
            float moveSpeed,
            float critRate,
            float critDamage
        )
        {
            MaxHp = maxHp;
            MaxMana = maxMana;
            BaseAtk = baseAtk;
            BaseDef = baseDef;
            AttackSpeed = attackSpeed;
            MoveSpeed = moveSpeed;
            CritRate = critRate;
            CritDamage = critDamage;
        }
    }

    ///
    /// Tính toán chỉ số gốc và tăng trưởng Level 1..30 cho Raito, Yuui, Zakor
    /// Người mới chỉ cần gọi 1 hàm là có ngay bộ chỉ số chuẩn.
    ///
    public static class CharacterStatsCalculator
    {
        public const int MinLevel = 1;
        public const int MaxLevel = 30;
        public const float NaturalManaRegenPerSecond = 2f;

        /// Lấy chỉ số gốc ở Level 1 theo Class.
        public static CharacterStats GetBaseStats(CharacterClass characterClass)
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

        /// Tính chỉ số nhân vật tại Level bất kỳ (1..30) theo công thức
        public static CharacterStats CalculateStatsAtLevel(CharacterClass characterClass, int level)
        {
            int clampedLevel = Math.Clamp(level, MinLevel, MaxLevel);
            CharacterStats baseStats = GetBaseStats(characterClass);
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
    }
}
