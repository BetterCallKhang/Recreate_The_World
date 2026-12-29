using Game.Core.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.World.Interactables
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class ScenePortalTrigger : MonoBehaviour
    {
        [Header("Cấu hình chuyển Scene")]
        [Tooltip(
            "Tên scene đích sẽ tải khi Player đi vào vùng trigger. Để trống nếu chưa gắn map."
        )]
        [SerializeField]
        private string _targetSceneName;

        [Tooltip("Mã điểm xuất hiện ở scene đích (dùng cho hệ thống spawn sau này).")]
        [SerializeField]
        private string _targetSpawnId;

        [SerializeField]
        private BoxCollider2D _triggerCollider;

        private bool _isTriggered;

        public string TargetSceneName => _targetSceneName;

        public string TargetSpawnId => _targetSpawnId;

        private void Awake()
        {
            if (_triggerCollider == null)
            {
                _triggerCollider = GetComponent<BoxCollider2D>();
            }

            if (_triggerCollider != null)
            {
                _triggerCollider.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isTriggered || !other.CompareTag("Player"))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(_targetSceneName))
            {
                return;
            }

            _isTriggered = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadScene(_targetSceneName);
            }
            else
            {
                SceneManager.LoadScene(_targetSceneName);
            }
        }

        private void OnDrawGizmos()
        {
            BoxCollider2D col =
                _triggerCollider != null ? _triggerCollider : GetComponent<BoxCollider2D>();
            if (col == null)
            {
                return;
            }

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = string.IsNullOrWhiteSpace(_targetSceneName)
                ? new Color(0.2f, 0.8f, 1f, 0.35f)
                : new Color(0.2f, 1f, 0.45f, 0.45f);
            Gizmos.DrawCube(col.offset, col.size);
            Gizmos.color = new Color(1f, 1f, 1f, 0.85f);
            Gizmos.DrawWireCube(col.offset, col.size);
        }
    }
}
