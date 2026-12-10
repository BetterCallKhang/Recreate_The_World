namespace Game.Core.Common.Entities
{
    /// Bộ chỉ số nhân vật tại một cấp độ cụ thể (tỉ lệ % đã chuẩn hóa về thập phân).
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
}
