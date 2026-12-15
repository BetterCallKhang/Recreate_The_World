using System;

namespace Game.Core.Common.Entities
{
    // Dữ liệu cấu hình nhân vật đọc từ file JSON local (lớp dự phòng thứ 3 trong Hybrid DB > SO > JSON).
    [Serializable]
    public sealed class CharacterSnapshotJson
    {
        public string id;
        public string name;
        public string description;
        public int characterClass;
        public int weaponType;
        public int damageCategory;
        public float hp;
        public float mana;
        public float attack;
        public float defense;
        public float moveSpeed;
        public float attackSpeed;
        public float criticalRate;
        public float criticalDamage;

        public CharacterStats ToCharacterStats()
        {
            float normalizedCritRate = criticalRate > 1f ? criticalRate / 100f : criticalRate;
            float normalizedCritDmg = criticalDamage > 10f ? criticalDamage / 100f : criticalDamage;

            return new CharacterStats(
                maxHp: Math.Max(1f, hp),
                maxMana: Math.Max(0f, mana),
                baseAtk: Math.Max(0f, attack),
                baseDef: Math.Max(0f, defense),
                attackSpeed: Math.Max(0.01f, attackSpeed),
                moveSpeed: Math.Max(0f, moveSpeed),
                critRate: Math.Clamp(normalizedCritRate, 0f, 1f),
                critDamage: Math.Max(1f, normalizedCritDmg)
            );
        }
    }
}
