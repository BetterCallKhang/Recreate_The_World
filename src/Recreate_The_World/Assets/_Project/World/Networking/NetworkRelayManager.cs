using System;
using System.Threading.Tasks;
using Game.Core.Common.Enums;
using Game.Core.Services;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace Game.World.Networking
{
    // Quản lý tạo phòng (Host sinh Join Code) và vào phòng (Client nhập Join Code) qua Unity Relay + NGO.
    public sealed class NetworkRelayManager : MonoBehaviour
    {
        [SerializeField]
        private int _defaultMaxPlayers = 3;

        [SerializeField]
        private string _connectionType = "dtls";

        [Header(
            "Prefab nhân vật theo Class (phải có NetworkObject & đăng ký trong NetworkPrefabs)"
        )]
        [SerializeField]
        private GameObject _warriorPrefab;

        [SerializeField]
        private GameObject _archerPrefab;

        [SerializeField]
        private GameObject _magePrefab;

        [SerializeField]
        private Vector3 _baseSpawnPosition = Vector3.zero;

        [SerializeField]
        private float _spawnSpacingX = 1.5f;

        private int _spawnedPlayerIndex;
        private bool _approvalRegistered;
        private bool _disconnectCallbackRegistered;

        public static NetworkRelayManager Instance { get; private set; }

        public string CurrentJoinCode { get; private set; }
        public bool IsBusy { get; private set; }
        public string LastError { get; private set; }

        public event Action<string> OnJoinCodeCreated;

        // Khởi tạo singleton duy nhất cho NetworkRelayManager trong scene.
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        // Hủy đăng ký callback duyệt kết nối và dọn singleton khi object bị hủy.
        private void OnDestroy()
        {
            UnregisterConnectionApproval();
            UnregisterDisconnectCallback();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        // Tạo phòng Co-op Online qua Unity Relay, khởi động Host và trả về mã Join Code 6 ký tự.
        public async Task<string> StartHostWithRelayAsync(int maxPlayers = -1)
        {
            if (IsBusy)
            {
                return null;
            }

            IsBusy = true;
            LastError = string.Empty;

            try
            {
                await EnsureUnityServicesSignedInAsync();

                int targetPlayers = maxPlayers > 1 ? maxPlayers : _defaultMaxPlayers;
                int maxConnections = Mathf.Max(1, targetPlayers - 1);

                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(
                    maxConnections
                );
                string joinCode = await RelayService.Instance.GetJoinCodeAsync(
                    allocation.AllocationId
                );

                UnityTransport transport = ResolveUnityTransport();
                if (transport == null)
                {
                    LastError = "Không tìm thấy NetworkManager / UnityTransport trong scene.";
                    return null;
                }

                RelayServerData relayServerData = new RelayServerData(allocation, _connectionType);
                transport.SetRelayServerData(relayServerData);

                RemoveOfflinePlayers();
                ConfigureLocalConnectionPayload();
                RegisterConnectionApproval();
                RegisterDisconnectCallback();
                _spawnedPlayerIndex = 0;

                if (!NetworkManager.Singleton.StartHost())
                {
                    LastError = "Không thể khởi động Host.";
                    return null;
                }

                CurrentJoinCode = joinCode;
                OnJoinCodeCreated?.Invoke(joinCode);
                Debug.Log($"[NetworkRelayManager] Host started. Join Code: {joinCode}");
                return joinCode;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Debug.LogError(
                    $"[NetworkRelayManager] StartHostWithRelayAsync failed: {ex.Message}"
                );
                return null;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Tham gia phòng Co-op Online của Host bằng mã Join Code qua Unity Relay.
        public async Task<bool> StartClientWithRelayAsync(string joinCode)
        {
            if (IsBusy)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(joinCode))
            {
                LastError = "Vui lòng nhập Join Code.";
                return false;
            }

            IsBusy = true;
            LastError = string.Empty;

            try
            {
                await EnsureUnityServicesSignedInAsync();

                string trimmedCode = joinCode.Trim().ToUpperInvariant();
                JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(
                    trimmedCode
                );

                UnityTransport transport = ResolveUnityTransport();
                if (transport == null)
                {
                    LastError = "Không tìm thấy NetworkManager / UnityTransport trong scene.";
                    return false;
                }

                RelayServerData relayServerData = new RelayServerData(
                    joinAllocation,
                    _connectionType
                );
                transport.SetRelayServerData(relayServerData);

                RemoveOfflinePlayers();
                ConfigureLocalConnectionPayload();
                RegisterDisconnectCallback();

                if (!NetworkManager.Singleton.StartClient())
                {
                    LastError = "Không thể kết nối Client.";
                    return false;
                }

                CurrentJoinCode = trimmedCode;
                Debug.Log($"[NetworkRelayManager] Client joining with code: {trimmedCode}");
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Debug.LogError(
                    $"[NetworkRelayManager] StartClientWithRelayAsync failed: {ex.Message}"
                );
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Ngắt kết nối phiên Netcode hiện tại, xóa Join Code và khôi phục nhân vật chế độ offline.
        public void Disconnect()
        {
            CurrentJoinCode = string.Empty;
            UnregisterConnectionApproval();
            UnregisterDisconnectCallback();

            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkManager.Singleton.Shutdown();
            }

            RespawnOfflinePlayer();
        }

        // Đăng ký lắng nghe sự kiện mất kết nối (ví dụ Host tắt phòng) để tự động quay về chế độ offline.
        private void RegisterDisconnectCallback()
        {
            if (!_disconnectCallbackRegistered && NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
                _disconnectCallbackRegistered = true;
            }
        }

        // Gỡ callback mất kết nối khi tắt hoặc hủy NetworkRelayManager.
        private void UnregisterDisconnectCallback()
        {
            if (_disconnectCallbackRegistered && NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
                _disconnectCallbackRegistered = false;
            }
        }

        // Khi Client cục bộ bị ngắt kết nối (Host đóng phòng), tự động quay về chơi offline với đúng nhân vật của mình.
        private void HandleClientDisconnected(ulong clientId)
        {
            if (NetworkManager.Singleton == null)
            {
                return;
            }

            if (
                clientId == NetworkManager.Singleton.LocalClientId
                && !NetworkManager.Singleton.IsServer
            )
            {
                CurrentJoinCode = string.Empty;
                UnregisterDisconnectCallback();
                NetworkManager.Singleton.Shutdown();
                RespawnOfflinePlayer();
            }
        }

        // Spawn lại đúng nhân vật của tài khoản hiện tại ở chế độ offline nếu chưa có nhân vật nào trong scene.
        private void RespawnOfflinePlayer()
        {
            GameObject[] existingPlayers = GameObject.FindGameObjectsWithTag("Player");
            for (int i = 0; i < existingPlayers.Length; i++)
            {
                if (
                    existingPlayers[i] != null
                    && (
                        !existingPlayers[i].TryGetComponent(out NetworkObject netObj)
                        || !netObj.IsSpawned
                    )
                )
                {
                    return;
                }
            }

            CharacterClass currentClass = CharacterSelectionSession.Instance.SelectedClass;
            GameObject prefab = ResolvePrefabForClass(currentClass);
            if (prefab != null)
            {
                Instantiate(prefab, _baseSpawnPosition, Quaternion.identity);
            }
        }

        // Đóng gói class nhân vật đang chọn của tài khoản vào ConnectionData để gửi lên Host khi kết nối.
        private void ConfigureLocalConnectionPayload()
        {
            if (NetworkManager.Singleton == null)
            {
                return;
            }

            // Cả Host và Client đều phải bật ConnectionApproval và tắt EnableSceneManagement giống nhau
            // để không bị NetworkConfig mismatch và không bị NGO ép reload scene về màn đăng nhập.
            NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
            NetworkManager.Singleton.NetworkConfig.EnableSceneManagement = false;
            CharacterClass selectedClass = CharacterSelectionSession.Instance.SelectedClass;
            NetworkManager.Singleton.NetworkConfig.ConnectionData = new[] { (byte)selectedClass };
        }

        // Bật chế độ ConnectionApproval trên Host để tự chọn đúng Prefab nhân vật cho từng client.
        private void RegisterConnectionApproval()
        {
            if (NetworkManager.Singleton == null)
            {
                return;
            }

            NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
            if (!_approvalRegistered)
            {
                NetworkManager.Singleton.ConnectionApprovalCallback += HandleConnectionApproval;
                _approvalRegistered = true;
            }
        }

        // Gỡ callback ConnectionApproval khi tắt hoặc hủy NetworkRelayManager.
        private void UnregisterConnectionApproval()
        {
            if (_approvalRegistered && NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.ConnectionApprovalCallback -= HandleConnectionApproval;
                _approvalRegistered = false;
            }
        }

        // Duyệt kết nối trên Host: đọc class từ payload để spawn đúng Prefab nhân vật và tách vị trí spawn.
        private void HandleConnectionApproval(
            NetworkManager.ConnectionApprovalRequest request,
            NetworkManager.ConnectionApprovalResponse response
        )
        {
            CharacterClass requestedClass = CharacterClass.Warrior;
            if (request.Payload != null && request.Payload.Length > 0)
            {
                byte rawValue = request.Payload[0];
                if (Enum.IsDefined(typeof(CharacterClass), (int)rawValue))
                {
                    requestedClass = (CharacterClass)rawValue;
                }
            }
            else if (
                NetworkManager.Singleton != null
                && request.ClientNetworkId == NetworkManager.Singleton.LocalClientId
            )
            {
                requestedClass = CharacterSelectionSession.Instance.SelectedClass;
            }

            GameObject targetPrefab = ResolvePrefabForClass(requestedClass);
            if (targetPrefab != null && targetPrefab.TryGetComponent(out NetworkObject netObj))
            {
                response.PlayerPrefabHash = netObj.PrefabIdHash;
            }
            else
            {
                Debug.LogWarning(
                    $"[NetworkRelayManager] Khong tim thay Prefab hoac thieu NetworkObject cho class {requestedClass}."
                );
            }

            Vector3 spawnPos =
                _baseSpawnPosition + Vector3.right * (_spawnedPlayerIndex * _spawnSpacingX);
            _spawnedPlayerIndex++;

            response.Approved = true;
            response.CreatePlayerObject = true;
            response.Position = spawnPos;
            response.Rotation = Quaternion.identity;
        }

        // Ánh xạ CharacterClass sang Prefab nhân vật tương ứng (Raito, Zakor, Yuui).
        private GameObject ResolvePrefabForClass(CharacterClass characterClass)
        {
            return characterClass switch
            {
                CharacterClass.Warrior => _warriorPrefab,
                CharacterClass.Archer => _archerPrefab,
                CharacterClass.Mage => _magePrefab,
                _ => _warriorPrefab,
            };
        }

        // Đảm bảo Unity Services đã khởi tạo và đăng nhập ẩn danh trước khi gọi Unity Relay.
        private static async Task EnsureUnityServicesSignedInAsync()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
        }

        // Xóa các nhân vật offline chưa spawn qua Netcode để tránh trùng nhân vật khi vào Co-op Online.
        private static void RemoveOfflinePlayers()
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            for (int i = 0; i < players.Length; i++)
            {
                GameObject player = players[i];
                if (
                    player != null
                    && (!player.TryGetComponent(out NetworkObject netObj) || !netObj.IsSpawned)
                )
                {
                    Destroy(player);
                }
            }
        }

        // Lấy component UnityTransport đang gắn trên NetworkManager.Singleton.
        private static UnityTransport ResolveUnityTransport()
        {
            if (NetworkManager.Singleton == null)
            {
                return null;
            }

            return NetworkManager.Singleton.GetComponent<UnityTransport>();
        }
    }
}
