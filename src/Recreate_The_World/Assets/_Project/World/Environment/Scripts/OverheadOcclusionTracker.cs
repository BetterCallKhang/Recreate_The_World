using Unity.Netcode;
using UnityEngine;

namespace Game.World.Environment
{
    public sealed class OverheadOcclusionTracker : MonoBehaviour
    {
        private static readonly int PlayerOcclusionPosId = Shader.PropertyToID(
            "_PlayerOcclusionPos"
        );

        [Header("Mục tiêu theo dõi")]
        [Tooltip("Để trống sẽ tự tìm nhân vật LocalClient hoặc object có tag Player.")]
        [SerializeField]
        private Transform _target;

        [Tooltip("Độ lệch tâm vùng làm mờ theo trục Y (mặc định nâng lên ngang thân nhân vật).")]
        [SerializeField]
        private Vector2 _centerOffset = new Vector2(0f, 0.4f);

        private void OnDisable()
        {
            Shader.SetGlobalVector(PlayerOcclusionPosId, Vector4.zero);
        }

        private void OnDestroy()
        {
            Shader.SetGlobalVector(PlayerOcclusionPosId, Vector4.zero);
        }

        private void LateUpdate()
        {
            Transform tracked = ResolveTarget();
            if (tracked == null)
            {
                Shader.SetGlobalVector(PlayerOcclusionPosId, Vector4.zero);
                return;
            }

            Vector3 pos = tracked.position;
            Shader.SetGlobalVector(
                PlayerOcclusionPosId,
                new Vector4(pos.x + _centerOffset.x, pos.y + _centerOffset.y, 1f, 0f)
            );
        }

        private Transform ResolveTarget()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkObject localPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject;
                if (localPlayer != null)
                {
                    _target = localPlayer.transform;
                    return _target;
                }
            }

            if (_target == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    _target = playerObj.transform;
                }
            }

            return _target;
        }
    }
}
