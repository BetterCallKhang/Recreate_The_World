using Game.Core.Common.Enums;

namespace Game.Core.Interfaces
{
    // Hợp đồng nhận sát thương dùng chung cho Enemy, Boss và mục tiêu chiến đấu (không tạo phụ thuộc chéo giữa các module).
    public interface IDamageable
    {
        float Defense { get; }
        ElementType Element { get; }
        float ElementalResistance { get; }
        bool IsDead { get; }

        void TakeDamage(float finalDamage, bool isCritical);
    }
}
