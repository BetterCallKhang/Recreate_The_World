using System;
using Game.Core.Common.Entities;

namespace Game.Core.Common.DTOs
{
    // DTO ánh xạ response JSON từ GET /api/items/{itemId}/weapon.
    [Serializable]
    public sealed class WeaponResponseDto
    {
        public string id;
        public string itemId;
        public string name;
        public string description;
        public string rarity;
        public int requiredLevel;
        public float attackBonus;
        public float attackSpeedBonus;
        public float attackRange;
        public float criticalRateBonus;
        public float criticalDamageBonus;
        public float manaBonus;
        public float manaRegenBonus;
        public int buyPrice;
        public int sellPrice;
        public string passiveEffect;

        public WeaponRecord ToWeaponRecord()
        {
            return new WeaponRecord
            {
                Id = id,
                ItemId = itemId,
                Name = name,
                Description = description,
                Rarity = rarity,
                RequiredLevel = requiredLevel,
                AttackBonus = attackBonus,
                AttackSpeedBonus = attackSpeedBonus,
                AttackRange = attackRange,
                CriticalRateBonus = criticalRateBonus,
                CriticalDamageBonus = criticalDamageBonus,
                ManaBonus = manaBonus,
                ManaRegenBonus = manaRegenBonus,
                BuyPrice = buyPrice,
                SellPrice = sellPrice,
                PassiveEffect = passiveEffect,
            };
        }
    }
}
