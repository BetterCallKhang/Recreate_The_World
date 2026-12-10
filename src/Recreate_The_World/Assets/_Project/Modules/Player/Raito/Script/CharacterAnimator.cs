using UnityEngine;

namespace Game.Modules.Player.Raito.Script
{
    ///
    /// Điều khiển Animator chuẩn 4 hướng cho nhân vật (dùng chung cho AC_CharacterBase và mọi AnimatorOverrideController).
    /// Sử dụng StringToHash để tối ưu hiệu năng, không cấp phát chuỗi trong Update.
    ///
    [RequireComponent(typeof(Animator))]
    public sealed class CharacterAnimator : MonoBehaviour
    {
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int CastSkillHash = Animator.StringToHash("CastSkill");
        private static readonly int DashHash = Animator.StringToHash("Dash");
        private static readonly int HurtHash = Animator.StringToHash("Hurt");
        private static readonly int SkillHash = Animator.StringToHash("Skill");
        private static readonly int TelegraphHash = Animator.StringToHash("Telegraph");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        [SerializeField]
        private Animator _animator;

        private Vector2 _lastFacingDirection = Vector2.down;

        ///
        /// Cache component Animator ngay trong Awake().
        ///
        private void Awake()
        {
            if (_animator == null)
            {
                _animator = GetComponent<Animator>();
            }
        }

        ///
        /// Cập nhật hướng nhìn 4 chiều (giữ nguyên hướng cuối khi đứng yên) và tốc độ di chuyển.
        ///
        /// <param name="moveDirection">Vector hướng di chuyển.</param>
        /// <param name="speed">Độ lớn tốc độ hiện tại.</param>
        public void UpdateMovement(Vector2 moveDirection, float speed)
        {
            if (_animator == null)
            {
                return;
            }

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                _lastFacingDirection = SnapToFourDirections(moveDirection);
                _animator.SetFloat(MoveXHash, _lastFacingDirection.x);
                _animator.SetFloat(MoveYHash, _lastFacingDirection.y);
            }

            _animator.SetFloat(SpeedHash, speed);
        }

        /// Kích hoạt trạng thái Attack.
        public void TriggerAttack() => SetTriggerSafe(AttackHash);

        /// Kích hoạt trạng thái CastSkill.
        public void TriggerCastSkill() => SetTriggerSafe(CastSkillHash);

        /// Kích hoạt trạng thái Dash.
        public void TriggerDash() => SetTriggerSafe(DashHash);

        /// Kích hoạt trạng thái Hurt.
        public void TriggerHurt() => SetTriggerSafe(HurtHash);

        /// Kích hoạt trạng thái Skill.
        public void TriggerSkill() => SetTriggerSafe(SkillHash);

        /// Kích hoạt trạng thái Telegraph (cảnh báo chiêu).
        public void TriggerTelegraph() => SetTriggerSafe(TelegraphHash);

        /// Đặt trạng thái chết cho nhân vật.
        public void SetDead(bool isDead)
        {
            if (_animator != null)
            {
                _animator.SetBool(IsDeadHash, isDead);
            }
        }

        /// Đặt trạng thái hồi sinh cho nhân vật.
        private void SetTriggerSafe(int triggerHash)
        {
            if (_animator != null)
            {
                _animator.SetTrigger(triggerHash);
            }
        }

        ///
        /// Chuẩn hóa vector bất kỳ về 1 trong 4 hướng (Up, Down, Left, Right) cho Pixel Art 4 hướng.
        ///
        private static Vector2 SnapToFourDirections(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                return direction.x > 0f ? Vector2.right : Vector2.left;
            }

            return direction.y > 0f ? Vector2.up : Vector2.down;
        }
    }
}
