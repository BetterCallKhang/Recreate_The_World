using System.Collections;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Cấu hình nguồn VFX 4 hướng dùng cho MeleeAttackExecutor.
    public struct MeleeAttackVisualConfig
    {
        public GameObject DefaultSlashPrefab;
        public GameObject SlashUpPrefab;
        public GameObject SlashDownPrefab;
        public GameObject SlashLeftPrefab;
        public GameObject SlashRightPrefab;
        public Transform SpawnOrigin;
        public Vector2 OffsetUp;
        public Vector2 OffsetDown;
        public Vector2 OffsetLeft;
        public Vector2 OffsetRight;
        public bool AttachVfxToPlayer;
        public SpriteRenderer OwnerSpriteRenderer;
    }

    // Thực thi đòn chém cận chiến 4 hướng dùng Object Pooling (không Instantiate/Destroy lặp lại).
    public sealed class MeleeAttackExecutor : MonoBehaviour, IAttackExecutor
    {
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        private MeleeAttackVisualConfig _config;
        private AttackVfxPool _vfxPool;
        private bool _isInitialized;

        public void Initialize(MeleeAttackVisualConfig config)
        {
            _config = config;
            if (_vfxPool == null)
            {
                _vfxPool = new AttackVfxPool(transform);
            }

            _isInitialized = true;
        }

        public void Execute(in AttackExecutionRequest request)
        {
            if (!_isInitialized)
            {
                return;
            }

            Vector2 dir = SnapToCardinalDirection(
                request.Direction.sqrMagnitude > 0.0001f ? request.Direction : Vector2.down
            );

            GameObject prefab = ResolvePrefabForDirection(dir, out bool shouldRotateDefault);
            if (prefab == null)
            {
                return;
            }

            Vector3 origin =
                _config.SpawnOrigin != null ? _config.SpawnOrigin.position : transform.position;
            Vector2 dirOffset = GetOffsetForDirection(dir);
            Vector3 spawnPos = origin + new Vector3(dirOffset.x, dirOffset.y, 0f);

            Transform parent = _config.AttachVfxToPlayer ? transform : null;
            GameObject vfx = _vfxPool.Rent(
                prefab,
                spawnPos,
                prefab.transform.localRotation,
                parent
            );
            if (vfx == null)
            {
                return;
            }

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

            ApplySortingOrder(vfx);

            MeleeWeaponHitbox hitbox = vfx.GetComponentInChildren<MeleeWeaponHitbox>(true);
            if (hitbox != null)
            {
                hitbox.Configure(request.HitboxContext);
            }

            float speedMultiplier = request.SpeedMultiplier > 0f ? request.SpeedMultiplier : 1f;
            ApplyVfxAnimatorSpeedAndRestart(vfx, speedMultiplier);

            if (request.VfxLifetime > 0f)
            {
                StartCoroutine(
                    ReturnToPoolAfterDelayCoroutine(
                        prefab,
                        vfx,
                        request.VfxLifetime / speedMultiplier
                    )
                );
            }
        }

        private void OnDestroy()
        {
            _vfxPool?.Clear();
        }

        private IEnumerator ReturnToPoolAfterDelayCoroutine(
            GameObject prefab,
            GameObject instance,
            float delaySeconds
        )
        {
            yield return new WaitForSeconds(delaySeconds);
            _vfxPool?.Return(prefab, instance);
        }

        private static void ApplyVfxAnimatorSpeedAndRestart(GameObject vfx, float speedMultiplier)
        {
            Animator[] animators = vfx.GetComponentsInChildren<Animator>();
            for (int i = 0; i < animators.Length; i++)
            {
                animators[i].speed = speedMultiplier;
                animators[i].Play(0, -1, 0f);
            }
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

            if (dir.y > 0.5f && _config.SlashUpPrefab != null)
            {
                return _config.SlashUpPrefab;
            }

            if (dir.y < -0.5f && _config.SlashDownPrefab != null)
            {
                return _config.SlashDownPrefab;
            }

            if (dir.x < -0.5f && _config.SlashLeftPrefab != null)
            {
                return _config.SlashLeftPrefab;
            }

            if (dir.x > 0.5f && _config.SlashRightPrefab != null)
            {
                return _config.SlashRightPrefab;
            }

            shouldRotateDefault = true;
            return _config.DefaultSlashPrefab;
        }

        private Vector2 GetOffsetForDirection(Vector2 dir)
        {
            if (dir.y > 0.5f)
            {
                return _config.OffsetUp;
            }

            if (dir.y < -0.5f)
            {
                return _config.OffsetDown;
            }

            if (dir.x < -0.5f)
            {
                return _config.OffsetLeft;
            }

            return _config.OffsetRight;
        }

        private static Vector2 SnapToCardinalDirection(Vector2 dir)
        {
            if (Mathf.Abs(dir.y) >= Mathf.Abs(dir.x))
            {
                return dir.y >= 0f ? Vector2.up : Vector2.down;
            }

            return dir.x >= 0f ? Vector2.right : Vector2.left;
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

        private void ApplySortingOrder(GameObject vfx)
        {
            if (_config.OwnerSpriteRenderer == null)
            {
                return;
            }

            int baseOrder = _config.OwnerSpriteRenderer.sortingOrder - 1;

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
                renderers[i].sortingLayerID = _config.OwnerSpriteRenderer.sortingLayerID;
                renderers[i].sortingOrder = baseOrder + (renderers[i].sortingOrder - minOrder);
            }
        }
    }
}
