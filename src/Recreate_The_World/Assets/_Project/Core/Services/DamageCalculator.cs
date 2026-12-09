using System;

namespace Game.Core.Services
{
    ///  Hệ nguyên tố và vật lý
    public enum ElementType
    {
        Physical = 0,
        Neutral = 1,
        Fire = 2,
        Water = 3,
        Ice = 4,
    }

    ///
    /// Công thức tính sát thương chuẩn (Master Damage Formula)
    ///
    public static class DamageCalculator
    {
        ///
        /// Tính hệ số khắc chế nguyên tố: Hỏa -> Băng -> Thủy -> Hỏa (x1.50), ngược lại (x0.75), còn lại (x1.00).
        ///
        public static float GetElementalMultiplier(ElementType attacker, ElementType defender)
        {
            if (attacker == ElementType.Physical || attacker == ElementType.Neutral)
            {
                return 1.00f;
            }

            if (
                (attacker == ElementType.Fire && defender == ElementType.Ice)
                || (attacker == ElementType.Ice && defender == ElementType.Water)
                || (attacker == ElementType.Water && defender == ElementType.Fire)
            )
            {
                return 1.50f;
            }

            if (
                (attacker == ElementType.Ice && defender == ElementType.Fire)
                || (attacker == ElementType.Water && defender == ElementType.Ice)
                || (attacker == ElementType.Fire && defender == ElementType.Water)
            )
            {
                return 0.75f;
            }

            return 1.00f;
        }

        ///
        /// Tính sát thương cuối cùng
        ///
        public static float CalculateDamage(
            float baseAtk,
            float weaponAtk,
            float bonusAtkPct,
            float skillMultiplier,
            float elementalDmgPct,
            bool isCritical,
            float critDamageMultiplier,
            int attackerLevel,
            float targetDef,
            float armorPenPct,
            float targetRes,
            ElementType attackerElement,
            ElementType defenderElement
        )
        {
            if (targetRes >= 1.0f)
            {
                return 0f;
            }

            float effectiveElementalPct =
                attackerElement == ElementType.Physical ? 0f : elementalDmgPct;
            float baseOutput =
                (baseAtk + weaponAtk)
                * (1f + bonusAtkPct)
                * skillMultiplier
                * (1f + effectiveElementalPct);

            float critMultiplier = isCritical ? Math.Max(1.0f, critDamageMultiplier) : 1.0f;
            float defDenominator =
                (attackerLevel + 100f) + Math.Max(0f, targetDef * (1f - armorPenPct));
            float defMultiplier = (attackerLevel + 100f) / defDenominator;

            float resMultiplier = targetRes >= 0f ? 1f - targetRes : 1f - (targetRes / 2f);
            float elementalMultiplier = GetElementalMultiplier(attackerElement, defenderElement);

            return Math.Max(
                0f,
                baseOutput * critMultiplier * defMultiplier * resMultiplier * elementalMultiplier
            );
        }
    }
}
