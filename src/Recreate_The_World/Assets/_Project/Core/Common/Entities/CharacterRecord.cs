using System;

namespace Game.Core.Common.Entities
{
    ///
    /// Dữ liệu nhân vật đọc từ bảng characters (V2__add_characters_table.sql).
    ///
    public sealed class CharacterRecord
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ClassName { get; set; }
        public string Description { get; set; }
        public int Hp { get; set; }
        public int Mana { get; set; }
        public int ManaGen { get; set; }
        public int Attack { get; set; }
        public decimal AttackSpeed { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }

        /// Tỉ lệ chí mạng trong DB (0..100, ví dụ 10.00 = 10%).
        public decimal CriticalRate { get; set; }

        /// Sát thương chí mạng trong DB (ví dụ 150.00 = 150% hoặc 1.50).
        public decimal CriticalDamage { get; set; }
    }
}
