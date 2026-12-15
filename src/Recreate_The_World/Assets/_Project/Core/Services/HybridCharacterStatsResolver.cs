using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Services
{
    // Nguồn dữ liệu đã được chọn theo thứ tự ưu tiên Hybrid: Database > ScriptableObject > JSON > Fallback.
    public enum CharacterStatsSource
    {
        Database = 0,
        ScriptableObject = 1,
        JsonCache = 2,
        FallbackDefault = 3,
    }

    // Giải quyết chỉ số gốc của nhân vật theo đúng kiến trúc Hybrid (DB > SO > JSON).
    public static class HybridCharacterStatsResolver
    {
        public static CharacterStats ResolveBaseStats(
            CharacterClass characterClass,
            CharacterRecord dbRecord,
            CharacterStats? soStats,
            CharacterSnapshotJson jsonSnapshot,
            out CharacterStatsSource resolvedSource
        )
        {
            if (dbRecord != null && dbRecord.Hp > 0)
            {
                resolvedSource = CharacterStatsSource.Database;
                return CharacterStatsCalculator.FromDatabase(dbRecord);
            }

            if (soStats.HasValue && soStats.Value.MaxHp > 0f)
            {
                resolvedSource = CharacterStatsSource.ScriptableObject;
                return soStats.Value;
            }

            if (jsonSnapshot != null && jsonSnapshot.hp > 0f)
            {
                resolvedSource = CharacterStatsSource.JsonCache;
                return jsonSnapshot.ToCharacterStats();
            }

            resolvedSource = CharacterStatsSource.FallbackDefault;
            return CharacterStatsCalculator.GetFallbackBaseStats(characterClass);
        }

        public static WeaponType GetDefaultWeaponType(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Warrior => WeaponType.Sword,
                CharacterClass.Archer => WeaponType.Bow,
                CharacterClass.Mage => WeaponType.Staff,
                _ => WeaponType.Sword,
            };
        }

        public static DamageCategory GetDefaultDamageCategory(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Mage => DamageCategory.Magical,
                _ => DamageCategory.Physical,
            };
        }
    }
}
