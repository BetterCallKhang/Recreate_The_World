using Game.Core.Common.Enums;

namespace Game.Core.Common.Entities
{
    // Bản ghi dữ liệu vũ khí nạp từ Database (GET /api/items/{itemId}/weapon) theo GDD v2.3 Mục 22.1.
    public sealed class WeaponRecord
    {
        public const string StarterWarriorItemId = "30000000-0000-0000-0000-000000000001";
        public const string StarterArcherItemId = "30000000-0000-0000-0000-000000000003";
        public const string StarterMageItemId = "30000000-0000-0000-0000-000000000005";

        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Rarity { get; set; }
        public int RequiredLevel { get; set; }
        public float AttackBonus { get; set; }
        public float AttackSpeedBonus { get; set; }
        public float AttackRange { get; set; }
        public float CriticalRateBonus { get; set; }
        public float CriticalDamageBonus { get; set; }
        public float ManaBonus { get; set; }
        public float ManaRegenBonus { get; set; }
        public int BuyPrice { get; set; }
        public int SellPrice { get; set; }
        public string PassiveEffect { get; set; }

        // Chuẩn hóa tỷ lệ chí mạng cộng thêm về số thập phân 0..1 (DB lưu 0..100).
        public float NormalizedCritRateBonus =>
            CriticalRateBonus > 1f ? CriticalRateBonus / 100f : CriticalRateBonus;

        // Chuẩn hóa sát thương chí mạng cộng thêm về số thập phân (DB lưu 0..100).
        public float NormalizedCritDamageBonus =>
            CriticalDamageBonus > 10f ? CriticalDamageBonus / 100f : CriticalDamageBonus;

        // Trả về ItemId của vũ khí khởi đầu chuẩn trong DB cho từng class nhân vật.
        public static string GetStarterItemId(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Warrior => StarterWarriorItemId,
                CharacterClass.Archer => StarterArcherItemId,
                CharacterClass.Mage => StarterMageItemId,
                _ => StarterWarriorItemId,
            };
        }

        // Fallback dữ liệu vũ khí khởi đầu chuẩn GDD v2.3 Mục 22.1 khi chưa tải được từ Database.
        public static WeaponRecord GetStarterFallback(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Warrior => new WeaponRecord
                {
                    Id = "31000000-0000-0000-0000-000000000001",
                    ItemId = StarterWarriorItemId,
                    Name = "Kiếm Sắt Lính Mới",
                    Description =
                        "Vũ khí khởi đầu hệ Vật lý cho Warrior (Raito). Chém cận chiến hình quạt 120 độ, tầm 1.6 units.",
                    Rarity = "COMMON",
                    RequiredLevel = 1,
                    AttackBonus = 10f,
                    AttackSpeedBonus = 0f,
                    AttackRange = 0f,
                    CriticalRateBonus = 0f,
                    CriticalDamageBonus = 0f,
                    ManaBonus = 0f,
                    ManaRegenBonus = 0f,
                    BuyPrice = 100,
                    SellPrice = 30,
                },
                CharacterClass.Archer => new WeaponRecord
                {
                    Id = "31000000-0000-0000-0000-000000000003",
                    ItemId = StarterArcherItemId,
                    Name = "Cung Thợ Săn",
                    Description = "Vũ khí khởi đầu hệ Vật lý cho Archer (Zakor).",
                    Rarity = "COMMON",
                    RequiredLevel = 1,
                    AttackBonus = 15f,
                    AttackSpeedBonus = 0f,
                    AttackRange = 8.5f,
                    BuyPrice = 100,
                    SellPrice = 30,
                },
                CharacterClass.Mage => new WeaponRecord
                {
                    Id = "31000000-0000-0000-0000-000000000005",
                    ItemId = StarterMageItemId,
                    Name = "Trượng Học Viện",
                    Description = "Vũ khí khởi đầu cho Mage (Yuui).",
                    Rarity = "COMMON",
                    RequiredLevel = 1,
                    AttackBonus = 18f,
                    AttackSpeedBonus = 0f,
                    AttackRange = 7.0f,
                    ManaBonus = 30f,
                    BuyPrice = 100,
                    SellPrice = 30,
                },
                _ => GetStarterFallback(CharacterClass.Warrior),
            };
        }
    }
}
