using Game.Core.Common.Entities;
using Unity.Netcode;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Đồng bộ quyền điều khiển, vị trí, animation 4 hướng và VFX chém của nhân vật qua Netcode for GameObjects.
    // Khi chơi Single-player (không spawn qua NetworkManager), script không can thiệp vào hành vi gốc.
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(CharacterAnimator))]
    public sealed class NetworkPlayerSync : NetworkBehaviour
    {
        [SerializeField]
        private PlayerMovement _playerMovement;

        [SerializeField]
        private PlayerAttack _playerAttack;

        [SerializeField]
        private CharacterAnimator _characterAnimator;

        [SerializeField]
        private Rigidbody2D _body;

        [SerializeField]
        private float _remotePositionLerpSpeed = 15f;

        private readonly NetworkVariable<Vector2> _netPosition = new NetworkVariable<Vector2>(
            default,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        private readonly NetworkVariable<Vector2> _netFacing = new NetworkVariable<Vector2>(
            Vector2.down,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        private readonly NetworkVariable<float> _netSpeed = new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        private readonly NetworkVariable<float> _netWeaponAttack = new NetworkVariable<float>(
            12f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        private readonly NetworkVariable<float> _netWeaponCritRate = new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        private readonly NetworkVariable<float> _netWeaponCritDamage = new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner
        );

        // Cache các component điều khiển di chuyển, tấn công, animation và Rigidbody2D.
        private void Awake()
        {
            if (_playerMovement == null)
            {
                TryGetComponent(out _playerMovement);
            }

            if (_playerAttack == null)
            {
                TryGetComponent(out _playerAttack);
            }

            if (_characterAnimator == null)
            {
                TryGetComponent(out _characterAnimator);
            }

            if (_body == null)
            {
                TryGetComponent(out _body);
            }
        }

        // Phân quyền điều khiển cục bộ theo IsOwner và đăng ký đồng bộ đòn đánh khi nhân vật spawn qua mạng.
        public override void OnNetworkSpawn()
        {
            bool isLocalOwner = IsOwner;

            if (_playerMovement != null)
            {
                _playerMovement.SetLocalControlled(isLocalOwner);
            }

            if (_playerAttack != null)
            {
                _playerAttack.SetLocalControlled(isLocalOwner);
                if (isLocalOwner)
                {
                    _playerAttack.OnLocalAttackExecuted += HandleLocalAttackExecuted;
                    _playerAttack.OnEquippedWeaponChanged += HandleEquippedWeaponChanged;
                    SyncWeaponStatsToNetwork(_playerAttack.EquippedWeapon);
                }
            }

            if (isLocalOwner)
            {
                _netPosition.Value = transform.position;
                _netFacing.Value =
                    _characterAnimator != null
                        ? _characterAnimator.LastFacingDirection
                        : Vector2.down;
                _netSpeed.Value = 0f;
            }
            else if (_body != null)
            {
                _body.bodyType = RigidbodyType2D.Kinematic;
            }
        }

        // Hủy đăng ký sự kiện tấn công cục bộ khi nhân vật bị despawn khỏi mạng.
        public override void OnNetworkDespawn()
        {
            if (_playerAttack != null)
            {
                _playerAttack.OnLocalAttackExecuted -= HandleLocalAttackExecuted;
                _playerAttack.OnEquippedWeaponChanged -= HandleEquippedWeaponChanged;
            }
        }

        // Owner gửi vị trí, hướng nhìn, tốc độ lên mạng; máy khác nội suy vị trí và cập nhật animation 4 hướng.
        private void Update()
        {
            if (!IsSpawned)
            {
                return;
            }

            if (IsOwner)
            {
                _netPosition.Value = transform.position;
                if (_characterAnimator != null)
                {
                    _netFacing.Value = _characterAnimator.LastFacingDirection;
                }

                _netSpeed.Value = _body != null ? _body.linearVelocity.magnitude : 0f;
                return;
            }

            Vector3 targetPos = new Vector3(
                _netPosition.Value.x,
                _netPosition.Value.y,
                transform.position.z
            );
            transform.position = Vector3.Lerp(
                transform.position,
                targetPos,
                Time.deltaTime * _remotePositionLerpSpeed
            );

            if (_characterAnimator != null)
            {
                _characterAnimator.UpdateMovement(_netFacing.Value, _netSpeed.Value);
            }
        }

        // Đồng bộ chỉ số vũ khí (nạp từ Database) của Owner lên NetworkVariable để Host tính sát thương chuẩn.
        private void HandleEquippedWeaponChanged(WeaponRecord weapon)
        {
            if (IsSpawned && IsOwner)
            {
                SyncWeaponStatsToNetwork(weapon);
            }
        }

        // Ghi chỉ số vũ khí hiện tại vào các NetworkVariable.
        private void SyncWeaponStatsToNetwork(WeaponRecord weapon)
        {
            if (weapon == null)
            {
                return;
            }

            _netWeaponAttack.Value = weapon.AttackBonus;
            _netWeaponCritRate.Value = weapon.NormalizedCritRateBonus;
            _netWeaponCritDamage.Value = weapon.NormalizedCritDamageBonus;
        }

        // Khi local player tung đòn đánh, gửi hướng đánh lên Server để Host xử lý Hitbox và phát VFX cho máy khác.
        private void HandleLocalAttackExecuted(Vector2 direction)
        {
            if (IsSpawned && IsOwner)
            {
                NotifyAttackServerRpc(direction);
            }
        }

        // RPC nhận yêu cầu tấn công trên Host: nếu là đòn từ Client thì Host bật Hitbox gây damage, rồi phát VFX tới các Client khác.
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void NotifyAttackServerRpc(Vector2 direction)
        {
            if (!IsOwner && _playerAttack != null)
            {
                _playerAttack.PlayServerAuthoritativeAttack(
                    direction,
                    _netWeaponAttack.Value,
                    _netWeaponCritRate.Value,
                    _netWeaponCritDamage.Value
                );
            }

            PlayAttackVfxClientRpc(direction);
        }

        // RPC phát hiệu ứng vệt chém VFX 4 hướng trên các Client khác (không chạy lại trên Host đã spawn Hitbox).
        [Rpc(SendTo.NotOwner)]
        private void PlayAttackVfxClientRpc(Vector2 direction)
        {
            if (IsServer)
            {
                return;
            }

            if (_playerAttack != null)
            {
                _playerAttack.PlayRemoteAttackVfx(direction);
            }
        }
    }
}
