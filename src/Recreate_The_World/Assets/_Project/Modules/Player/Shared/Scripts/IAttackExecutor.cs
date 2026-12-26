using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Gói dữ liệu thực thi 1 đòn đánh (dùng struct để tránh cấp phát heap trên mỗi nhát đánh).
    public struct AttackExecutionRequest
    {
        public Vector2 Direction;
        public float SpeedMultiplier;
        public float VfxLifetime;
        public WeaponHitboxContext HitboxContext;
    }

    // Interface chiến lược thực thi đòn đánh theo Composition (Cận chiến / Cung tên / Phép thuật).
    public interface IAttackExecutor
    {
        void Execute(in AttackExecutionRequest request);
    }
}
