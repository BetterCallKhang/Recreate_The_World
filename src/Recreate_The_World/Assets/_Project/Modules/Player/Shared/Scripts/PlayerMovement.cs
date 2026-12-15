using Game.Core.Interfaces;
using Game.Core.Managers;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Điều khiển di chuyển 8 hướng cho nhân vật thông qua IInputReader tập trung
    // (không tự đọc phím hay gắn PlayerInput riêng) và đồng bộ animation 4 hướng qua CharacterAnimator.
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CharacterAnimator))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("Cấu hình di chuyển")]
        [Tooltip("Tốc độ di chuyển cơ bản (theo GDD v2.0, Raito = 10, Yuui = 9, Zakor = 8).")]
        [SerializeField]
        private float _moveSpeed = 10f;

        [Tooltip(
            "Chỉ nhân vật có cờ này = true mới nhận input từ bàn phím (dùng để tách Single-player và Co-op)."
        )]
        [SerializeField]
        private bool _isLocalControlled = true;

        [SerializeField]
        private Rigidbody2D _body;

        [SerializeField]
        private CharacterAnimator _characterAnimator;

        private IInputReader _inputReader;
        private Vector2 _moveInput;

        public float MoveSpeed => _moveSpeed;

        // Cập nhật tốc độ di chuyển từ PlayerState mà không ghi ngược vào ScriptableObject.
        public void SetMoveSpeed(float moveSpeed)
        {
            _moveSpeed = Mathf.Max(0f, moveSpeed);
        }

        // Tiêm IInputReader trực tiếp (ưu tiên dùng khi khởi tạo qua Bootstrap hoặc Unit/PlayMode test).
        public void BindInput(IInputReader inputReader)
        {
            _inputReader = inputReader;
        }

        // Bật hoặc tắt quyền nhận input cục bộ cho nhân vật này (hỗ trợ Single-player & Co-op).
        public void SetLocalControlled(bool isLocalControlled)
        {
            _isLocalControlled = isLocalControlled;
            if (!_isLocalControlled)
            {
                _moveInput = Vector2.zero;
                if (_body != null)
                {
                    _body.linearVelocity = Vector2.zero;
                }
            }
        }

        private void Awake()
        {
            if (_body == null)
            {
                _body = GetComponent<Rigidbody2D>();
            }

            if (_characterAnimator == null)
            {
                _characterAnimator = GetComponent<CharacterAnimator>();
            }
        }

        private void Update()
        {
            if (!_isLocalControlled)
            {
                _moveInput = Vector2.zero;
                if (_characterAnimator != null)
                {
                    _characterAnimator.UpdateMovement(Vector2.zero, 0f);
                }
                return;
            }

            IInputReader reader = _inputReader ?? GameManager.Instance?.InputReader;

            if (reader == null || !reader.IsGameplayInputEnabled)
            {
                _moveInput = Vector2.zero;
            }
            else
            {
                Vector2 rawInput = new Vector2(reader.MoveX, reader.MoveY);
                _moveInput = rawInput.sqrMagnitude > 1f ? rawInput.normalized : rawInput;
            }

            if (_characterAnimator != null)
            {
                _characterAnimator.UpdateMovement(_moveInput, _moveInput.magnitude);
            }
        }

        private void FixedUpdate()
        {
            if (_body != null)
            {
                _body.linearVelocity = _moveInput * _moveSpeed;
            }
        }
    }
}
