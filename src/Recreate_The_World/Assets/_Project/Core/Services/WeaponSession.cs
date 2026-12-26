using System.Collections.Generic;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Services
{
    // Phiên lưu trữ dữ liệu vũ khí đã nạp từ Database cho từng class nhân vật xuyên suốt runtime.
    public sealed class WeaponSession
    {
        private static WeaponSession _instance;
        private readonly Dictionary<CharacterClass, WeaponRecord> _equippedByClass =
            new Dictionary<CharacterClass, WeaponRecord>();

        public static WeaponSession Instance => _instance ??= new WeaponSession();

        // Lưu vũ khí đã tải từ Database hoặc vừa trang bị cho một class nhân vật.
        public void SetEquippedWeapon(CharacterClass characterClass, WeaponRecord weapon)
        {
            if (weapon == null)
            {
                return;
            }

            _equippedByClass[characterClass] = weapon;
        }

        // Lấy vũ khí đang trang bị (ưu tiên bản đã tải từ Database, fallback về vũ khí khởi đầu GDD v2.3).
        public WeaponRecord GetEquippedWeapon(CharacterClass characterClass)
        {
            if (
                _equippedByClass.TryGetValue(characterClass, out WeaponRecord weapon)
                && weapon != null
            )
            {
                return weapon;
            }

            return WeaponRecord.GetStarterFallback(characterClass);
        }

        public bool HasDatabaseWeapon(CharacterClass characterClass) =>
            _equippedByClass.ContainsKey(characterClass);

        public void Clear()
        {
            _equippedByClass.Clear();
        }
    }
}
