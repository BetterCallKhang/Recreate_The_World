using Game.Core.Utilities;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

namespace Game.World.Camera
{
    // Điều khiển Cinemachine 3 (2D) dùng chung cho Raito, Yuui và Zakor:
    // - Tầm nhìn OrthographicSize = 7.
    // - Camera smoothing mượt qua CinemachinePositionComposer (Damping).
    // - Giới hạn biên bản đồ qua CinemachineConfiner2D và kiểm chứng góc/cạnh map.
    [RequireComponent(typeof(CinemachineCamera))]
    [RequireComponent(typeof(CinemachinePositionComposer))]
    [RequireComponent(typeof(CinemachineConfiner2D))]
    public sealed class PlayerCameraController : MonoBehaviour
    {
        [Header("Tầm nhìn & Độ mượt (Smoothing)")]
        [SerializeField, Min(1f)]
        private float _orthographicSize = 7f;

        [Tooltip(
            "Độ trễ làm mượt chuyển động camera theo trục X/Y (0 = bám cứng, 0.15-0.3 = mượt)."
        )]
        [SerializeField]
        private Vector2 _damping = new Vector2(0.2f, 0.2f);

        [SerializeField, Min(0f)]
        private float _cameraDistance = 10f;

        [Header("Mục tiêu & Giới hạn Biên Bản đồ")]
        [Tooltip("Nhân vật cần follow. Nếu để trống sẽ tự tìm theo tag Player.")]
        [SerializeField]
        private Transform _followTarget;

        [Tooltip(
            "PolygonCollider2D hoặc CompositeCollider2D bao biên bản đồ để chặn camera vượt rìa."
        )]
        [SerializeField]
        private Collider2D _mapBoundsCollider;

        [SerializeField]
        private CinemachineCamera _cinemachineCamera;

        [SerializeField]
        private CinemachinePositionComposer _positionComposer;

        [SerializeField]
        private CinemachineConfiner2D _confiner2D;

        private void Awake()
        {
            if (_cinemachineCamera == null)
            {
                _cinemachineCamera = GetComponent<CinemachineCamera>();
            }

            if (_positionComposer == null)
            {
                _positionComposer = GetComponent<CinemachinePositionComposer>();
            }

            if (_confiner2D == null)
            {
                _confiner2D = GetComponent<CinemachineConfiner2D>();
            }

            ApplyLensSettings();
            ApplySmoothingSettings();
            ApplyMapBounds(_mapBoundsCollider);
        }

        // Gán mục tiêu follow ban đầu khi scene khởi chạy.
        private void Start()
        {
            TryBindFollowTarget();
        }

        // Đảm bảo camera luôn bám đúng nhân vật của màn hình hiện tại (LocalClient.PlayerObject khi Co-op).
        private void LateUpdate()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkObject localPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject;
                if (localPlayer != null && _followTarget != localPlayer.transform)
                {
                    SetFollowTarget(localPlayer.transform);
                }

                return;
            }

            if (_followTarget == null)
            {
                TryBindFollowTarget();
            }
        }

        // Tìm và gán nhân vật mục tiêu ưu tiên LocalClient khi chơi Online, fallback về tag Player khi chơi đơn.
        private void TryBindFollowTarget()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkObject localPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject;
                if (localPlayer != null)
                {
                    SetFollowTarget(localPlayer.transform);
                    return;
                }
            }

            if (_followTarget == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    _followTarget = playerObj.transform;
                }
            }

            if (_followTarget != null)
            {
                SetFollowTarget(_followTarget);
            }
        }

        // Gán nhân vật cần camera đi theo.
        public void SetFollowTarget(Transform target)
        {
            _followTarget = target;
            if (_cinemachineCamera != null)
            {
                _cinemachineCamera.Target.TrackingTarget = target;
            }
        }

        // Cập nhật vùng biên bản đồ mới (chặn cả 4 cạnh và 4 góc map).
        public void ApplyMapBounds(Collider2D mapBoundsCollider)
        {
            _mapBoundsCollider = mapBoundsCollider;
            if (_confiner2D == null)
            {
                return;
            }

            _confiner2D.BoundingShape2D = mapBoundsCollider;
            _confiner2D.InvalidateBoundingShapeCache();
        }

        // Tính vị trí camera đã kẹp trong biên bản đồ cho một tọa độ bất kỳ (hỗ trợ kiểm tra góc & cạnh map).
        public Vector2 GetClampedCameraPosition(Vector2 targetPosition, float aspectRatio)
        {
            if (_mapBoundsCollider == null)
            {
                return targetPosition;
            }

            Bounds bounds = _mapBoundsCollider.bounds;
            (float clampedX, float clampedY) = CameraBoundsMath.ClampPosition(
                targetPosition.x,
                targetPosition.y,
                _orthographicSize,
                aspectRatio,
                bounds.min.x,
                bounds.min.y,
                bounds.max.x,
                bounds.max.y
            );
            return new Vector2(clampedX, clampedY);
        }

        private void ApplyLensSettings()
        {
            if (_cinemachineCamera == null)
            {
                return;
            }

            LensSettings lens = _cinemachineCamera.Lens;
            lens.OrthographicSize = _orthographicSize;
            _cinemachineCamera.Lens = lens;
        }

        private void ApplySmoothingSettings()
        {
            if (_positionComposer == null)
            {
                return;
            }

            _positionComposer.CameraDistance = _cameraDistance;
            _positionComposer.Damping = new Vector3(
                Mathf.Max(0f, _damping.x),
                Mathf.Max(0f, _damping.y),
                0f
            );
        }
    }
}
