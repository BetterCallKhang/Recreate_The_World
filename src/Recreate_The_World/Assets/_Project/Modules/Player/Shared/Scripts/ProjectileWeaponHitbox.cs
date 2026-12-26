using System;
using Game.Core.Interfaces;
using Game.Core.Services;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Đạn VFX tầm xa (mũi tên Zakor / Magic Missile Yuui): bay thẳng theo hướng bắn, tính sát thương theo GDD v2.3 và tự trả về Object Pool.
    [RequireComponent(typeof(Collider2D))]
    public sealed class ProjectileWeaponHitbox : MonoBehaviour
    {
        [SerializeField]
        private Collider2D _hitboxCollider;

        private WeaponHitboxContext _context;
        private Vector2 _direction;
        private float _speed;
        private float _maxRange;
        private float _traveledDistance;
        private bool _isActive;
        private Action<GameObject> _onReturnToPool;

        public void Launch(
            Vector2 direction,
            float speed,
            float maxRange,
            WeaponHitboxContext context,
            Action<GameObject> onReturnToPool
        )
        {
            _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _speed = Mathf.Max(0.5f, speed);
            _maxRange = Mathf.Max(0.5f, maxRange);
            _context = context;
            _onReturnToPool = onReturnToPool;
            _traveledDistance = 0f;
            _isActive = true;

            if (_hitboxCollider == null)
            {
                TryGetComponent(out _hitboxCollider);
            }

            if (_hitboxCollider != null)
            {
                _hitboxCollider.isTrigger = true;
                _hitboxCollider.enabled = true;
            }
        }

        public void ResetProjectile()
        {
            _isActive = false;
            _traveledDistance = 0f;
            _onReturnToPool = null;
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

        private void Update()
        {
            if (!_isActive)
            {
                return;
            }

            float step = _speed * Time.deltaTime;
            transform.position += new Vector3(_direction.x * step, _direction.y * step, 0f);
            _traveledDistance += step;

            if (_traveledDistance >= _maxRange)
            {
                Despawn();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isActive || other == null)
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
            if (target != null)
            {
                if (target.IsDead)
                {
                    return;
                }

                if (_context.CanDealDamage)
                {
                    ApplyDamage(target);
                }

                Despawn();
                return;
            }

            if (!other.isTrigger && !other.CompareTag("Player"))
            {
                Despawn();
            }
        }

        private void ApplyDamage(IDamageable target)
        {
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

        private void Despawn()
        {
            if (!_isActive)
            {
                return;
            }

            Action<GameObject> callback = _onReturnToPool;
            ResetProjectile();
            if (callback != null)
            {
                callback.Invoke(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
