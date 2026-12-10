using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Modules.Player.Raito.Script
{
    /// <summary>
    /// Điều khiển di chuyển 8 hướng cho Raito bằng Unity Input System (PlayerInput)
    /// và đồng bộ animation 4 hướng qua CharacterAnimator.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CharacterAnimator))]
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("Cấu hình di chuyển")]
        [Tooltip("Tốc độ di chuyển cơ bản (theo GDD v2.0, Raito có Speed = 10).")]
        [SerializeField]
        private float _moveSpeed = 10f;

        [SerializeField]
        private Rigidbody2D _body;

        [SerializeField]
        private CharacterAnimator _characterAnimator;

        [SerializeField]
        private PlayerInput _playerInput;

        private InputAction _moveAction;
        private Vector2 _moveInput;

        /// <summary>
        /// Cache các component cần thiết và lấy Action "Move" từ PlayerInput.
        /// </summary>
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

            if (_playerInput == null)
            {
                _playerInput = GetComponent<PlayerInput>();
            }

            if (_playerInput != null && _playerInput.actions != null)
            {
                _moveAction = _playerInput.actions.FindAction(
                    "Gameplay/Move",
                    throwIfNotFound: false
                );
            }
        }

        /// <summary>
        /// Đọc input di chuyển mỗi frame và cập nhật hướng + tốc độ cho CharacterAnimator.
        /// </summary>
        private void Update()
        {
            if (_moveAction == null || !_moveAction.enabled)
            {
                _moveInput = Vector2.zero;
            }
            else
            {
                Vector2 rawInput = _moveAction.ReadValue<Vector2>();
                _moveInput = rawInput.sqrMagnitude > 1f ? rawInput.normalized : rawInput;
            }

            if (_characterAnimator != null)
            {
                _characterAnimator.UpdateMovement(_moveInput, _moveInput.magnitude);
            }
        }

        /// <summary>
        /// Áp dụng vận tốc di chuyển vào Rigidbody2D theo chu kỳ vật lý cố định.
        /// </summary>
        private void FixedUpdate()
        {
            if (_body != null)
            {
                _body.linearVelocity = _moveInput * _moveSpeed;
            }
        }
    }
}
