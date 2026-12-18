using System;
using Game.Core.Interfaces;
using Game.Core.Managers;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Xử lý tấn công và spawn VFX 4 hướng cho nhân vật (vẫn cho phép vừa chạy vừa đánh).
    [RequireComponent(typeof(CharacterAnimator))]
    public sealed class PlayerAttack : MonoBehaviour
    {
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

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
        private Camera _aimCamera;

        private IInputReader _inputReader;
        private IInputReader _subscribedReader;
        private float _nextAttackTime;

        public float AttackSpeed { get; private set; }
        public float AttackCooldown => _attackCooldown;

        public event Action<Vector2> OnLocalAttackExecuted;

        // Cập nhật tốc độ đánh (đòn/giây) từ PlayerState (Hybrid DB > SO > JSON).
        public void SetAttackSpeed(float attacksPerSecond)
        {
            AttackSpeed = Mathf.Max(0.05f, attacksPerSecond);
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

            if (_aimCamera == null)
            {
                _aimCamera = Camera.main;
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

            if (TryGetMouseAimDirection(out Vector2 aimDirection) && _characterAnimator != null)
            {
                _characterAnimator.SetFacingDirection(aimDirection, _vfxLifetime);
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
                _characterAnimator != null ? _characterAnimator.LastFacingDirection : Vector2.down;
            OnLocalAttackExecuted?.Invoke(attackDir);
        }

        // Phát VFX tấn công theo hướng nhận từ mạng (dùng cho remote player trong Co-op Online).
        public void PlayRemoteAttackVfx(Vector2 direction)
        {
            if (_characterAnimator != null && direction.sqrMagnitude > 0.001f)
            {
                _characterAnimator.SetFacingDirection(direction, _vfxLifetime);
            }

            SpawnAttackVfx();
        }

        // Gọi từ Animation Event tại frame vung vũ khí trong 4 clip Attack_up/down/left/right.
        public void SpawnAttackVfx()
        {
            Vector2 dir =
                _characterAnimator != null ? _characterAnimator.LastFacingDirection : Vector2.down;

            GameObject prefab = ResolvePrefabForDirection(dir, out bool shouldRotateDefault);
            if (prefab == null)
            {
                return;
            }

            Vector3 origin =
                _vfxSpawnOrigin != null ? _vfxSpawnOrigin.position : transform.position;
            Vector2 dirOffset = GetOffsetForDirection(dir);
            Vector3 spawnPos = origin + new Vector3(dirOffset.x, dirOffset.y, 0f);

            Transform parent = _attachVfxToPlayer ? transform : null;
            GameObject vfx = Instantiate(prefab, spawnPos, prefab.transform.localRotation, parent);

            bool usesDirectionalAnimator = TryApplyAnimatorDirection(vfx, dir);
            if (!usesDirectionalAnimator && shouldRotateDefault)
            {
                vfx.transform.localRotation =
                    Quaternion.Euler(0f, 0f, GetAngleForDirection(dir))
                    * prefab.transform.localRotation;

                if (dir.x < -0.5f || dir.y < -0.5f)
                {
                    Vector3 scale = vfx.transform.localScale;
                    scale.y = -Mathf.Abs(scale.y);
                    vfx.transform.localScale = scale;
                }
            }

            ApplySortingOrder(vfx, dir);

            float speedMultiplier = ResolveVfxSpeedMultiplier();
            ApplyVfxAnimatorSpeed(vfx, speedMultiplier);

            if (_vfxLifetime > 0f)
            {
                Destroy(vfx, _vfxLifetime / speedMultiplier);
            }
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

        private static void ApplyVfxAnimatorSpeed(GameObject vfx, float speedMultiplier)
        {
            if (Mathf.Approximately(speedMultiplier, 1f))
            {
                return;
            }

            Animator[] animators = vfx.GetComponentsInChildren<Animator>();
            for (int i = 0; i < animators.Length; i++)
            {
                animators[i].speed = speedMultiplier;
            }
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

        private static bool TryApplyAnimatorDirection(GameObject vfx, Vector2 dir)
        {
            Animator[] animators = vfx.GetComponentsInChildren<Animator>();
            bool appliedAny = false;

            for (int a = 0; a < animators.Length; a++)
            {
                Animator animator = animators[a];
                bool hasMoveX = false;
                bool hasMoveY = false;
                AnimatorControllerParameter[] parameters = animator.parameters;
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (parameters[i].nameHash == MoveXHash)
                    {
                        hasMoveX = true;
                    }
                    else if (parameters[i].nameHash == MoveYHash)
                    {
                        hasMoveY = true;
                    }
                }

                if (hasMoveX && hasMoveY)
                {
                    animator.SetFloat(MoveXHash, dir.x);
                    animator.SetFloat(MoveYHash, dir.y);
                    appliedAny = true;
                }
            }

            return appliedAny;
        }

        private GameObject ResolvePrefabForDirection(Vector2 dir, out bool shouldRotateDefault)
        {
            shouldRotateDefault = false;

            if (dir.y > 0.5f && _slashUpPrefab != null)
            {
                return _slashUpPrefab;
            }

            if (dir.y < -0.5f && _slashDownPrefab != null)
            {
                return _slashDownPrefab;
            }

            if (dir.x < -0.5f && _slashLeftPrefab != null)
            {
                return _slashLeftPrefab;
            }

            if (dir.x > 0.5f && _slashRightPrefab != null)
            {
                return _slashRightPrefab;
            }

            shouldRotateDefault = true;
            return _defaultSlashPrefab;
        }

        private Vector2 GetOffsetForDirection(Vector2 dir)
        {
            if (dir.y > 0.5f)
            {
                return _offsetUp;
            }

            if (dir.y < -0.5f)
            {
                return _offsetDown;
            }

            if (dir.x < -0.5f)
            {
                return _offsetLeft;
            }

            return _offsetRight;
        }

        private static float GetAngleForDirection(Vector2 dir)
        {
            if (dir.y > 0.5f)
            {
                return 90f;
            }

            if (dir.y < -0.5f)
            {
                return -90f;
            }

            if (dir.x < -0.5f)
            {
                return 180f;
            }

            return 0f;
        }

        private void ApplySortingOrder(GameObject vfx, Vector2 dir)
        {
            if (_playerSpriteRenderer == null)
            {
                return;
            }

            int baseOrder = _playerSpriteRenderer.sortingOrder - 1;

            SpriteRenderer[] renderers = vfx.GetComponentsInChildren<SpriteRenderer>();
            int minOrder = int.MaxValue;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].sortingOrder < minOrder)
                {
                    minOrder = renderers[i].sortingOrder;
                }
            }

            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sortingLayerID = _playerSpriteRenderer.sortingLayerID;
                renderers[i].sortingOrder = baseOrder + (renderers[i].sortingOrder - minOrder);
            }
        }
    }
}
