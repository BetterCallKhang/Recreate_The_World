using System;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using Unity.Netcode;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Điều phối Input, Cooldown, nạp vũ khí qua IWeaponApiClient và ủy quyền thực thi đòn đánh cho IAttackExecutor.
    [RequireComponent(typeof(CharacterAnimator))]
    public sealed class PlayerAttack : MonoBehaviour
    {
        [Header("Cấu hình tấn công")]
        [SerializeField]
        private bool _isLocalControlled = true;

        [SerializeField]
        private float _attackCooldown = 0.35f;

        [SerializeField]
        private bool _scaleVfxSpeedWithAttackSpeed = true;

        [SerializeField]
        private bool _spawnVfxOnTrigger = true;

        [SerializeField]
        private bool _triggerCharacterAttackWhenMoving;

        [Header("VFX 4 hướng (để trống nếu dùng 1 Prefab chung tự xoay)")]
        [SerializeField]
        private GameObject _defaultSlashPrefab;

        [SerializeField]
        private GameObject _slashUpPrefab;

        [SerializeField]
        private GameObject _slashDownPrefab;

        [SerializeField]
        private GameObject _slashLeftPrefab;

        [SerializeField]
        private GameObject _slashRightPrefab;

        [Header("Vị trí & hiển thị VFX (4 hướng)")]
        [SerializeField]
        private Transform _vfxSpawnOrigin;

        [SerializeField]
        private Vector2 _offsetUp = new Vector2(0f, 0.35f);

        [SerializeField]
        private Vector2 _offsetDown = new Vector2(0f, -0.35f);

        [SerializeField]
        private Vector2 _offsetLeft = new Vector2(-0.35f, 0f);

        [SerializeField]
        private Vector2 _offsetRight = new Vector2(0.35f, 0f);

        [SerializeField]
        private float _vfxLifetime = 0.4f;

        [SerializeField]
        private bool _attachVfxToPlayer = true;

        [SerializeField]
        private CharacterAnimator _characterAnimator;

        [SerializeField]
        private SpriteRenderer _playerSpriteRenderer;

        [SerializeField]
        private PlayerController _playerController;

        [SerializeField]
        private Camera _aimCamera;

        private IInputReader _inputReader;
        private IInputReader _subscribedReader;
        private IWeaponApiClient _weaponApiClient;
        private IAttackExecutor _attackExecutor;
        private float _nextAttackTime;
        private float _baseAttackSpeed = 1f;
        private Vector2 _lastAimDirection = Vector2.down;
        private bool _isDestroyed;

        public float AttackSpeed { get; private set; }
        public float AttackCooldown => _attackCooldown;
        public WeaponRecord EquippedWeapon { get; private set; }

        public event Action<Vector2> OnLocalAttackExecuted;
        public event Action<WeaponRecord> OnEquippedWeaponChanged;

        // Cập nhật tốc độ đánh gốc (đòn/giây) từ PlayerState (Hybrid DB > SO > JSON).
        public void SetAttackSpeed(float attacksPerSecond)
        {
            _baseAttackSpeed = Mathf.Max(0.05f, attacksPerSecond);
            RecalculateAttackSpeed();
        }

        // Gán vũ khí đang trang bị (nạp từ Database hoặc đổi vũ khí từ Inventory).
        public void SetEquippedWeapon(WeaponRecord weapon)
        {
            if (weapon == null)
            {
                return;
            }

            EquippedWeapon = weapon;
            RecalculateAttackSpeed();
            OnEquippedWeaponChanged?.Invoke(weapon);
        }

        // Cho phép inject IWeaponApiClient từ bên ngoài (DI hoặc unit test).
        public void BindWeaponApiClient(IWeaponApiClient weaponApiClient)
        {
            _weaponApiClient = weaponApiClient;
        }

        // Cho phép đổi chiến lược thực thi đòn đánh theo Composition (Melee / Ranged / Magic).
        public void SetAttackExecutor(IAttackExecutor attackExecutor)
        {
            _attackExecutor = attackExecutor;
        }

        private void RecalculateAttackSpeed()
        {
            float bonusSpeed = EquippedWeapon != null ? EquippedWeapon.AttackSpeedBonus : 0f;
            AttackSpeed = Mathf.Max(0.05f, _baseAttackSpeed + bonusSpeed);
            _attackCooldown = 1f / AttackSpeed;
        }

        public void BindInput(IInputReader inputReader)
        {
            UnsubscribeInput();
            _inputReader = inputReader;
            SubscribeInput();
        }

        public void SetLocalControlled(bool isLocalControlled)
        {
            _isLocalControlled = isLocalControlled;
        }

        private void Awake()
        {
            if (_characterAnimator == null)
            {
                _characterAnimator = GetComponent<CharacterAnimator>();
            }

            if (_playerSpriteRenderer == null)
            {
                _playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (_playerController == null)
            {
                TryGetComponent(out _playerController);
            }

            if (_aimCamera == null)
            {
                _aimCamera = Camera.main;
            }

            EnsureAttackExecutor();

            CharacterClass playerClass = ResolvePlayerClass();
            SetEquippedWeapon(WeaponSession.Instance.GetEquippedWeapon(playerClass));
        }

        private void Start()
        {
            CharacterClass playerClass = ResolvePlayerClass();
            if (!WeaponSession.Instance.HasDatabaseWeapon(playerClass))
            {
                LoadStarterWeaponFromDatabaseAsync(playerClass);
            }
        }

        private void OnEnable()
        {
            SubscribeInput();
        }

        private void Update()
        {
            if (_subscribedReader == null)
            {
                SubscribeInput();
            }
        }

        private void OnDisable()
        {
            UnsubscribeInput();
        }

        private void OnDestroy()
        {
            _isDestroyed = true;
        }

        private void EnsureAttackExecutor()
        {
            if (_attackExecutor != null)
            {
                return;
            }

            _attackExecutor = GetComponent<IAttackExecutor>();
            if (_attackExecutor == null)
            {
                MeleeAttackExecutor meleeExecutor = gameObject.AddComponent<MeleeAttackExecutor>();
                meleeExecutor.Initialize(BuildMeleeVisualConfig());
                _attackExecutor = meleeExecutor;
            }
            else if (_attackExecutor is MeleeAttackExecutor existingMelee)
            {
                existingMelee.Initialize(BuildMeleeVisualConfig());
            }
        }

        private MeleeAttackVisualConfig BuildMeleeVisualConfig()
        {
            return new MeleeAttackVisualConfig
            {
                DefaultSlashPrefab = _defaultSlashPrefab,
                SlashUpPrefab = _slashUpPrefab,
                SlashDownPrefab = _slashDownPrefab,
                SlashLeftPrefab = _slashLeftPrefab,
                SlashRightPrefab = _slashRightPrefab,
                SpawnOrigin = _vfxSpawnOrigin,
                OffsetUp = _offsetUp,
                OffsetDown = _offsetDown,
                OffsetLeft = _offsetLeft,
                OffsetRight = _offsetRight,
                AttachVfxToPlayer = _attachVfxToPlayer,
                OwnerSpriteRenderer = _playerSpriteRenderer,
            };
        }

        private void SubscribeInput()
        {
            IInputReader reader = _inputReader ?? GameManager.Instance?.InputReader;
            if (reader == null || reader == _subscribedReader)
            {
                return;
            }

            UnsubscribeInput();
            _subscribedReader = reader;
            _subscribedReader.OnAttackPressed += HandleAttackPressed;
        }

        private void UnsubscribeInput()
        {
            if (_subscribedReader != null)
            {
                _subscribedReader.OnAttackPressed -= HandleAttackPressed;
                _subscribedReader = null;
            }
        }

        private void HandleAttackPressed()
        {
            if (!_isLocalControlled || Time.time < _nextAttackTime)
            {
                return;
            }

            if (_subscribedReader == null || !_subscribedReader.IsGameplayInputEnabled)
            {
                return;
            }

            _nextAttackTime = Time.time + Mathf.Max(0.05f, _attackCooldown);

            if (TryGetMouseAimDirection(out Vector2 aimDirection))
            {
                _lastAimDirection = aimDirection;
                if (_characterAnimator != null)
                {
                    _characterAnimator.SetFacingDirection(aimDirection, _vfxLifetime);
                }
            }
            else if (_characterAnimator != null)
            {
                _lastAimDirection = _characterAnimator.LastFacingDirection;
            }

            if (_characterAnimator != null && _triggerCharacterAttackWhenMoving)
            {
                _characterAnimator.TriggerAttack();
            }

            if (_spawnVfxOnTrigger)
            {
                SpawnAttackVfx();
            }

            Vector2 attackDir =
                _lastAimDirection.sqrMagnitude > 0.0001f
                    ? _lastAimDirection
                    : (
                        _characterAnimator != null
                            ? _characterAnimator.LastFacingDirection
                            : Vector2.down
                    );
            OnLocalAttackExecuted?.Invoke(attackDir);
        }

        // Phát VFX tấn công theo hướng nhận từ mạng trên Client (chỉ hiển thị hình ảnh, không tính sát thương cục bộ).
        public void PlayRemoteAttackVfx(Vector2 direction)
        {
            if (direction.sqrMagnitude > 0.001f)
            {
                _lastAimDirection = direction.normalized;
                if (_characterAnimator != null)
                {
                    _characterAnimator.SetFacingDirection(direction, _vfxLifetime);
                }
            }

            ExecuteAttackInternal(canDealDamage: false);
        }

        // Chạy trên Host (Server) khi nhận RPC tấn công từ Client: bật Hitbox gây sát thương chuẩn Host-Authoritative.
        public void PlayServerAuthoritativeAttack(
            Vector2 direction,
            float weaponAttackBonus,
            float weaponCritRateBonus,
            float weaponCritDamageBonus
        )
        {
            if (direction.sqrMagnitude > 0.001f)
            {
                _lastAimDirection = direction.normalized;
                if (_characterAnimator != null)
                {
                    _characterAnimator.SetFacingDirection(direction, _vfxLifetime);
                }
            }

            ExecuteAttackInternal(
                canDealDamage: true,
                overrideWeaponStats: true,
                weaponAttackBonus: weaponAttackBonus,
                weaponCritRateBonus: weaponCritRateBonus,
                weaponCritDamageBonus: weaponCritDamageBonus
            );
        }

        // Gọi từ Animation Event tại frame vung vũ khí trong 4 clip Attack_up/down/left/right.
        public void SpawnAttackVfx()
        {
            // Single-player: tự tính sát thương. Co-op Online: chỉ Host (IsServer) tính sát thương trực tiếp.
            bool isOnline =
                NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
            bool canDealDamage =
                _isLocalControlled && (!isOnline || NetworkManager.Singleton.IsServer);
            ExecuteAttackInternal(canDealDamage);
        }

        // Đóng gói AttackExecutionRequest và ủy quyền cho IAttackExecutor hiện tại.
        private void ExecuteAttackInternal(
            bool canDealDamage,
            bool overrideWeaponStats = false,
            float weaponAttackBonus = 0f,
            float weaponCritRateBonus = 0f,
            float weaponCritDamageBonus = 0f
        )
        {
            EnsureAttackExecutor();
            if (_attackExecutor == null)
            {
                return;
            }

            Vector2 dir =
                _lastAimDirection.sqrMagnitude > 0.0001f
                    ? _lastAimDirection
                    : (
                        _characterAnimator != null
                            ? _characterAnimator.LastFacingDirection
                            : Vector2.down
                    );

            AttackExecutionRequest request = new AttackExecutionRequest
            {
                Direction = dir,
                SpeedMultiplier = ResolveVfxSpeedMultiplier(),
                VfxLifetime = _vfxLifetime,
                HitboxContext = BuildHitboxContext(
                    canDealDamage,
                    overrideWeaponStats,
                    weaponAttackBonus,
                    weaponCritRateBonus,
                    weaponCritDamageBonus
                ),
            };

            _attackExecutor.Execute(in request);
        }

        private WeaponHitboxContext BuildHitboxContext(
            bool canDealDamage,
            bool overrideWeaponStats,
            float overrideWeaponAttack,
            float overrideWeaponCritRate,
            float overrideWeaponCritDamage
        )
        {
            CharacterClass playerClass = ResolvePlayerClass();
            WeaponRecord weapon =
                EquippedWeapon ?? WeaponSession.Instance.GetEquippedWeapon(playerClass);
            PlayerState state = _playerController != null ? _playerController.State : null;

            float baseAtk = state != null ? state.Stats.BaseAtk : 15f;
            float baseCritRate = state != null ? state.Stats.CritRate : 0.10f;
            float baseCritDamage = state != null ? state.Stats.CritDamage : 1.50f;
            int attackerLevel = state != null ? state.Level : 1;

            float weaponAtk = overrideWeaponStats
                ? overrideWeaponAttack
                : (weapon != null ? weapon.AttackBonus : 0f);
            float weaponCritRate = overrideWeaponStats
                ? overrideWeaponCritRate
                : (weapon != null ? weapon.NormalizedCritRateBonus : 0f);
            float weaponCritDamage = overrideWeaponStats
                ? overrideWeaponCritDamage
                : (weapon != null ? weapon.NormalizedCritDamageBonus : 0f);

            ElementType attackElement =
                playerClass == CharacterClass.Mage ? ElementType.Neutral : ElementType.Physical;

            return new WeaponHitboxContext
            {
                OwnerRoot = transform,
                BaseAttack = baseAtk,
                WeaponAttack = weaponAtk,
                BonusAttackPct = 0f,
                SkillMultiplier = 1f,
                ElementalDamagePct = 0f,
                CritRate = baseCritRate + weaponCritRate,
                CritDamageMultiplier = baseCritDamage + weaponCritDamage,
                AttackerLevel = attackerLevel,
                ArmorPenPct = 0f,
                AttackElement = attackElement,
                CanDealDamage = canDealDamage,
            };
        }

        // Xác định class nhân vật hiện tại từ PlayerState hoặc CharacterSelectionSession.
        private CharacterClass ResolvePlayerClass()
        {
            if (_playerController != null && _playerController.State != null)
            {
                return _playerController.State.CharacterClass;
            }

            return CharacterSelectionSession.Instance.SelectedClass;
        }

        // Nạp vũ khí khởi đầu từ Backend thông qua IWeaponApiClient (tách biệt hoàn toàn khỏi UnityWebRequest).
        private async void LoadStarterWeaponFromDatabaseAsync(CharacterClass playerClass)
        {
            IWeaponApiClient apiClient = _weaponApiClient ?? GameManager.Instance?.WeaponApiClient;
            if (apiClient == null)
            {
                return;
            }

            string starterItemId = WeaponRecord.GetStarterItemId(playerClass);
            ApiResult<WeaponRecord> result = await apiClient.GetWeaponByItemIdAsync(starterItemId);
            if (_isDestroyed || result == null || !result.IsSuccess || result.Data == null)
            {
                return;
            }

            WeaponSession.Instance.SetEquippedWeapon(playerClass, result.Data);
            SetEquippedWeapon(result.Data);
        }

        private float ResolveVfxSpeedMultiplier()
        {
            if (!_scaleVfxSpeedWithAttackSpeed || _vfxLifetime <= 0f || _attackCooldown <= 0f)
            {
                return 1f;
            }

            // Nếu đánh nhanh hơn thời lượng clip VFX thì tăng tốc clip để không bị chồng đòn.
            return _vfxLifetime > _attackCooldown ? _vfxLifetime / _attackCooldown : 1f;
        }

        private bool TryGetMouseAimDirection(out Vector2 direction)
        {
            direction = Vector2.zero;
            if (_subscribedReader == null)
            {
                return false;
            }

            if (_aimCamera == null)
            {
                _aimCamera = Camera.main;
                if (_aimCamera == null)
                {
                    return false;
                }
            }

            Vector3 screenPos = new Vector3(
                _subscribedReader.AimScreenX,
                _subscribedReader.AimScreenY,
                Mathf.Abs(_aimCamera.transform.position.z - transform.position.z)
            );
            Vector3 worldPos = _aimCamera.ScreenToWorldPoint(screenPos);
            Vector2 delta = new Vector2(
                worldPos.x - transform.position.x,
                worldPos.y - transform.position.y
            );
            if (delta.sqrMagnitude <= 0.0001f)
            {
                return false;
            }

            direction = delta.normalized;
            return true;
        }
    }
}
