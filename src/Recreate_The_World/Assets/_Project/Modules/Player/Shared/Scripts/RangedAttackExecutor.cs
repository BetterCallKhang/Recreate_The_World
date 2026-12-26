using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Chế độ hiển thị vũ khí cầm tay khi bắn: xoay 360 độ theo chuột (Cung Zakor) hoặc 4 hướng theo player (Trượng Yuui).
    public enum RangedWeaponVisualMode
    {
        None = 0,
        Rotate360 = 1,
        FourDirectionSprites = 2,
    }

    // Chiến lược tấn công tầm xa (Zakor bắn cung 360 độ / Yuui cầm trượng 4 hướng bắn Magic Missile 360 độ) dùng Object Pooling.
    public sealed class RangedAttackExecutor : MonoBehaviour, IAttackExecutor
    {
        [Header("Cấu hình đạn VFX (bay 360 độ theo chuột)")]
        [SerializeField]
        private GameObject _projectilePrefab;

        [SerializeField]
        private float _projectileSpeed = 16f;

        [SerializeField]
        private float _maxRange = 8.5f;

        [SerializeField]
        private float _spawnOffsetDistance = 0.45f;

        [SerializeField]
        private float _projectileRotationOffset;

        [SerializeField]
        private Transform _spawnOrigin;

        [SerializeField]
        private SpriteRenderer _ownerSpriteRenderer;

        [Header("Hiển thị vũ khí cầm tay khi bắn (Cung / Trượng)")]
        [SerializeField]
        private RangedWeaponVisualMode _weaponVisualMode = RangedWeaponVisualMode.None;

        [SerializeField]
        private float _weaponShowDuration = 0.3f;

        [SerializeField]
        private float _weaponVisualDistance = 0.35f;

        [SerializeField]
        private float _weaponVisualScale = 1f;

        [SerializeField]
        private float _weaponRotationOffset;

        [SerializeField]
        private bool _flipWeaponYWhenAimingLeft = true;

        [Header("Chuỗi frame cho chế độ Rotate360 (ví dụ SPR_Bow_0..3)")]
        [SerializeField]
        private Sprite[] _weaponSequenceFrames;

        [SerializeField]
        private float _weaponSequenceFps = 14f;

        [Header("4 sprite cho chế độ FourDirectionSprites (ví dụ SPR_Staff 4 hướng)")]
        [SerializeField]
        private Sprite _weaponDownSprite;

        [SerializeField]
        private Sprite _weaponUpSprite;

        [SerializeField]
        private Sprite _weaponLeftSprite;

        [SerializeField]
        private Sprite _weaponRightSprite;

        private AttackVfxPool _vfxPool;
        private GameObject _weaponVisualObject;
        private SpriteRenderer _weaponVisualRenderer;
        private float _hideWeaponAtTime = -1f;
        private int _weaponFrameIndex;
        private float _weaponFrameTimer;

        private void Awake()
        {
            if (_ownerSpriteRenderer == null)
            {
                _ownerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            _vfxPool = new AttackVfxPool(transform);
            EnsureWeaponVisualObject();
        }

        private void Update()
        {
            if (_weaponVisualObject == null || !_weaponVisualObject.activeSelf)
            {
                return;
            }

            if (
                _weaponVisualMode == RangedWeaponVisualMode.Rotate360
                && _weaponSequenceFrames != null
                && _weaponSequenceFrames.Length > 1
                && _weaponSequenceFps > 0f
            )
            {
                _weaponFrameTimer += Time.deltaTime;
                float frameDuration = 1f / _weaponSequenceFps;
                if (_weaponFrameTimer >= frameDuration)
                {
                    int advance = Mathf.FloorToInt(_weaponFrameTimer / frameDuration);
                    _weaponFrameTimer -= advance * frameDuration;
                    _weaponFrameIndex = Mathf.Min(
                        _weaponSequenceFrames.Length - 1,
                        _weaponFrameIndex + advance
                    );
                    if (_weaponVisualRenderer != null)
                    {
                        _weaponVisualRenderer.sprite = _weaponSequenceFrames[_weaponFrameIndex];
                    }
                }
            }

            if (_hideWeaponAtTime > 0f && Time.time >= _hideWeaponAtTime)
            {
                _weaponVisualObject.SetActive(false);
                _hideWeaponAtTime = -1f;
            }
        }

        public void Execute(in AttackExecutionRequest request)
        {
            Vector2 dir =
                request.Direction.sqrMagnitude > 0.0001f
                    ? request.Direction.normalized
                    : Vector2.right;

            ShowWeaponVisual(dir);

            if (_projectilePrefab == null)
            {
                return;
            }

            if (_vfxPool == null)
            {
                _vfxPool = new AttackVfxPool(transform);
            }

            Vector3 origin = _spawnOrigin != null ? _spawnOrigin.position : transform.position;
            Vector3 spawnPos = origin + new Vector3(dir.x, dir.y, 0f) * _spawnOffsetDistance;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + _projectileRotationOffset;
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

            GameObject instance = _vfxPool.Rent(_projectilePrefab, spawnPos, rotation, null);
            if (instance == null)
            {
                return;
            }

            ApplySortingOrder(instance, 2);

            SpriteSequenceVfx sequence = instance.GetComponentInChildren<SpriteSequenceVfx>(true);
            if (sequence != null)
            {
                sequence.Restart();
            }

            ProjectileWeaponHitbox projectile =
                instance.GetComponentInChildren<ProjectileWeaponHitbox>(true);
            if (projectile != null)
            {
                projectile.Launch(
                    dir,
                    _projectileSpeed,
                    _maxRange,
                    request.HitboxContext,
                    ReturnProjectileToPool
                );
            }
        }

        private void EnsureWeaponVisualObject()
        {
            if (_weaponVisualMode == RangedWeaponVisualMode.None || _weaponVisualObject != null)
            {
                return;
            }

            _weaponVisualObject = new GameObject("WeaponVisual");
            _weaponVisualObject.transform.SetParent(transform, false);
            _weaponVisualRenderer = _weaponVisualObject.AddComponent<SpriteRenderer>();
            if (_ownerSpriteRenderer != null && _ownerSpriteRenderer.sharedMaterial != null)
            {
                _weaponVisualRenderer.sharedMaterial = _ownerSpriteRenderer.sharedMaterial;
            }

            _weaponVisualObject.SetActive(false);
        }

        private void ShowWeaponVisual(Vector2 aimDir)
        {
            if (_weaponVisualMode == RangedWeaponVisualMode.None)
            {
                return;
            }

            EnsureWeaponVisualObject();
            if (_weaponVisualObject == null || _weaponVisualRenderer == null)
            {
                return;
            }

            Vector3 localOrigin = _spawnOrigin != null ? _spawnOrigin.localPosition : Vector3.zero;
            float scale = _weaponVisualScale > 0f ? _weaponVisualScale : 1f;
            _weaponVisualObject.transform.localScale = new Vector3(scale, scale, 1f);

            if (_ownerSpriteRenderer != null)
            {
                _weaponVisualRenderer.sortingLayerID = _ownerSpriteRenderer.sortingLayerID;
                // Khi chỉ lên trên thì đặt vũ khí sau lưng player, còn lại đặt trước mặt player.
                bool aimingUp = Mathf.Abs(aimDir.y) >= Mathf.Abs(aimDir.x) && aimDir.y > 0f;
                _weaponVisualRenderer.sortingOrder =
                    _ownerSpriteRenderer.sortingOrder + (aimingUp ? -1 : 1);
            }

            if (_weaponVisualMode == RangedWeaponVisualMode.Rotate360)
            {
                float angle =
                    Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg + _weaponRotationOffset;
                _weaponVisualObject.transform.localPosition =
                    localOrigin + new Vector3(aimDir.x, aimDir.y, 0f) * _weaponVisualDistance;
                _weaponVisualObject.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                _weaponVisualRenderer.flipX = false;
                _weaponVisualRenderer.flipY = _flipWeaponYWhenAimingLeft && aimDir.x < 0f;

                _weaponFrameIndex = 0;
                _weaponFrameTimer = 0f;
                if (_weaponSequenceFrames != null && _weaponSequenceFrames.Length > 0)
                {
                    _weaponVisualRenderer.sprite = _weaponSequenceFrames[0];
                }
            }
            else if (_weaponVisualMode == RangedWeaponVisualMode.FourDirectionSprites)
            {
                Vector2 cardinal = SnapToCardinalDirection(aimDir);
                _weaponVisualObject.transform.localPosition =
                    localOrigin + new Vector3(cardinal.x, cardinal.y, 0f) * _weaponVisualDistance;
                _weaponVisualObject.transform.localRotation = Quaternion.identity;
                _weaponVisualRenderer.flipX = false;
                _weaponVisualRenderer.flipY = false;
                _weaponVisualRenderer.sprite = ResolveCardinalWeaponSprite(cardinal);
            }

            _weaponVisualObject.SetActive(true);
            _hideWeaponAtTime = Time.time + Mathf.Max(0.05f, _weaponShowDuration);
        }

        private Sprite ResolveCardinalWeaponSprite(Vector2 cardinal)
        {
            if (cardinal.y > 0.5f && _weaponUpSprite != null)
            {
                return _weaponUpSprite;
            }

            if (cardinal.y < -0.5f && _weaponDownSprite != null)
            {
                return _weaponDownSprite;
            }

            if (cardinal.x < -0.5f && _weaponLeftSprite != null)
            {
                return _weaponLeftSprite;
            }

            return _weaponRightSprite != null ? _weaponRightSprite : _weaponDownSprite;
        }

        private static Vector2 SnapToCardinalDirection(Vector2 dir)
        {
            if (Mathf.Abs(dir.y) >= Mathf.Abs(dir.x))
            {
                return dir.y >= 0f ? Vector2.up : Vector2.down;
            }

            return dir.x >= 0f ? Vector2.right : Vector2.left;
        }

        private void ReturnProjectileToPool(GameObject instance)
        {
            _vfxPool?.Return(_projectilePrefab, instance);
        }

        private void ApplySortingOrder(GameObject instance, int orderOffset)
        {
            if (_ownerSpriteRenderer == null)
            {
                return;
            }

            SpriteRenderer[] renderers = instance.GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sortingLayerID = _ownerSpriteRenderer.sortingLayerID;
                renderers[i].sortingOrder = _ownerSpriteRenderer.sortingOrder + orderOffset;
            }
        }

        private void OnDestroy()
        {
            _vfxPool?.Clear();
            if (_weaponVisualObject != null)
            {
                Destroy(_weaponVisualObject);
                _weaponVisualObject = null;
            }
        }
    }
}
