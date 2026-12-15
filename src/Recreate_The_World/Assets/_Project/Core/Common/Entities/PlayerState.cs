using System;
using Game.Core.Common.Enums;
using Game.Core.Services;

namespace Game.Core.Common.Entities
{
    // Trạng thái runtime riêng của nhân vật khi đang chơi (tách biệt hoàn toàn, không ghi ngược vào dữ liệu tĩnh).
    public sealed class PlayerState
    {
        private readonly CharacterStats _baseStats;

        public string CharacterId { get; }
        public string CharacterName { get; }
        public CharacterClass CharacterClass { get; }
        public WeaponType WeaponType { get; }
        public DamageCategory DamageCategory { get; }

        public int Level { get; private set; }
        public CharacterStats Stats { get; private set; }
        public float CurrentHp { get; private set; }
        public float CurrentMana { get; private set; }
        public bool IsDead => CurrentHp <= 0f;

        public PlayerState(
            string characterId,
            string characterName,
            CharacterClass characterClass,
            WeaponType weaponType,
            DamageCategory damageCategory,
            CharacterStats baseStats,
            int initialLevel = 1
        )
        {
            CharacterId = string.IsNullOrWhiteSpace(characterId)
                ? characterClass.ToString().ToLowerInvariant()
                : characterId;
            CharacterName = string.IsNullOrWhiteSpace(characterName)
                ? characterClass.ToString()
                : characterName;
            CharacterClass = characterClass;
            WeaponType = weaponType;
            DamageCategory = damageCategory;
            _baseStats = baseStats;

            Level = Math.Clamp(
                initialLevel,
                CharacterStatsCalculator.MinLevel,
                CharacterStatsCalculator.MaxLevel
            );
            Stats = CharacterStatsCalculator.CalculateStatsAtLevel(_baseStats, Level);
            CurrentHp = Stats.MaxHp;
            CurrentMana = Stats.MaxMana;
        }

        // Cập nhật cấp độ (1..30), tính lại chỉ số tối đa từ baseStats và hồi đầy HP/Mana.
        public void SetLevel(int newLevel)
        {
            Level = Math.Clamp(
                newLevel,
                CharacterStatsCalculator.MinLevel,
                CharacterStatsCalculator.MaxLevel
            );
            Stats = CharacterStatsCalculator.CalculateStatsAtLevel(_baseStats, Level);
            CurrentHp = Stats.MaxHp;
            CurrentMana = Stats.MaxMana;
        }

        // Trừ máu thực tế và trả về lượng máu còn lại.
        public float TakeDamage(float amount)
        {
            if (amount <= 0f || IsDead)
            {
                return CurrentHp;
            }

            CurrentHp = Math.Max(0f, CurrentHp - amount);
            return CurrentHp;
        }

        // Hồi máu nhưng không vượt quá MaxHp.
        public float Heal(float amount)
        {
            if (amount <= 0f || IsDead)
            {
                return CurrentHp;
            }

            CurrentHp = Math.Min(Stats.MaxHp, CurrentHp + amount);
            return CurrentHp;
        }

        // Tiêu hao Mana nếu đủ năng lượng.
        public bool TryConsumeMana(float amount)
        {
            if (amount < 0f || IsDead || CurrentMana < amount)
            {
                return false;
            }

            CurrentMana -= amount;
            return true;
        }

        // Hồi Mana tự nhiên theo thời gian (mặc định 2 Mana/giây theo GDD 6.3).
        public void RegenerateMana(float deltaTime)
        {
            if (deltaTime <= 0f || IsDead || CurrentMana >= Stats.MaxMana)
            {
                return;
            }

            CurrentMana = Math.Min(
                Stats.MaxMana,
                CurrentMana + CharacterStatsCalculator.NaturalManaRegenPerSecond * deltaTime
            );
        }
    }
}
