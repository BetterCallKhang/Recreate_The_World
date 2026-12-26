using System.Collections.Generic;
using Game.Core.Common.Enums;
using Game.Core.Interfaces;
using Game.Core.Services;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Thông số tính sát thương truyền từ Player + Vũ khí (DB) sang Hitbox thanh kiếm VFX.
    public struct WeaponHitboxContext
    {
        public Transform OwnerRoot;
        public float BaseAttack;
        public float WeaponAttack;
        public float BonusAttackPct;
        public float SkillMultiplier;
        public float ElementalDamagePct;
        public float CritRate;
        public float CritDamageMultiplier;
        public int AttackerLevel;
        public float ArmorPenPct;
        public ElementType AttackElement;
        public bool CanDealDamage;
    }

    // Hitbox 2D gắn trên lưỡi kiếm VFX: tính sát thương chuẩn Master Damage Formula (GDD v2.3 Mục 7.4).
    // Trong Co-op Online chỉ Host (Server) bật CanDealDamage = true để đảm bảo Host-Authoritative.
    [RequireComponent(typeof(Collider2D))]
    public sealed class MeleeWeaponHitbox : MonoBehaviour
    {
        [SerializeField]
        private Collider2D _hitboxCollider;

        private readonly HashSet<int> _hitTargetIds = new HashSet<int>();
        private WeaponHitboxContext _context;
        private bool _isConfigured;

        // Nhận dữ liệu sát thương từ PlayerAttack ngay khi VFX chém được spawn.
        public void Configure(WeaponHitboxContext context)
        {
            _context = context;
            _isConfigured = true;
            _hitTargetIds.Clear();

            if (_hitboxCollider == null)
            {
                TryGetComponent(out _hitboxCollider);
            }

            if (_hitboxCollider != null)
            {
                _hitboxCollider.isTrigger = true;
                _hitboxCollider.enabled = context.CanDealDamage;
            }
        }

        // Đặt lại trạng thái Hitbox trước khi trả VFX về Object Pool để tránh gây sát thương thừa.
        public void ResetHitbox()
        {
            _isConfigured = false;
            _hitTargetIds.Clear();
            if (_hitboxCollider != null)
            {
                _hitboxCollider.enabled = false;
            }
        }

        private void Awake()
        {
            if (_hitboxCollider == null)
            {
                TryGetComponent(out _hitboxCollider);
            }

            if (_hitboxCollider != null)
            {
                _hitboxCollider.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryApplyDamage(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryApplyDamage(other);
        }

        // Kiểm tra va chạm với mục tiêu IDamageable, tính sát thương chuẩn GDD v2.3 và trừ máu 1 lần/đòn.
        private void TryApplyDamage(Collider2D other)
        {
            if (!_isConfigured || !_context.CanDealDamage || other == null)
            {
                return;
            }

            if (
                _context.OwnerRoot != null
                && (
                    other.transform == _context.OwnerRoot
                    || other.transform.IsChildOf(_context.OwnerRoot)
                )
            )
            {
                return;
            }

            IDamageable target = other.GetComponentInParent<IDamageable>();
            if (target == null || target.IsDead)
            {
                return;
            }

            int targetId = ((Component)target).gameObject.GetInstanceID();
            if (!_hitTargetIds.Add(targetId))
            {
                return;
            }

            bool isCritical =
                _context.CritRate > 0f
                && UnityEngine.Random.value < Mathf.Clamp01(_context.CritRate);

            float finalDamage = DamageCalculator.CalculateDamage(
                baseAtk: _context.BaseAttack,
                weaponAtk: _context.WeaponAttack,
                bonusAtkPct: _context.BonusAttackPct,
                skillMultiplier: _context.SkillMultiplier > 0f ? _context.SkillMultiplier : 1f,
                elementalDmgPct: _context.ElementalDamagePct,
                isCritical: isCritical,
                critDamageMultiplier: _context.CritDamageMultiplier > 1f
                    ? _context.CritDamageMultiplier
                    : 1.5f,
                attackerLevel: Mathf.Max(1, _context.AttackerLevel),
                targetDef: target.Defense,
                armorPenPct: _context.ArmorPenPct,
                targetRes: target.ElementalResistance,
                attackerElement: _context.AttackElement,
                defenderElement: target.Element
            );

            target.TakeDamage(finalDamage, isCritical);
        }
    }
}
