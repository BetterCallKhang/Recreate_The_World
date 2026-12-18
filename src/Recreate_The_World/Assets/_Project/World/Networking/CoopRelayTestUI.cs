using Unity.Netcode;
using UnityEngine;

namespace Game.World.Networking
{
    // Giao diện test nhanh Host / Join Code qua Unity Relay (hỗ trợ test 2-4 cửa sổ bằng Multiplayer Play Mode).
    public sealed class CoopRelayTestUI : MonoBehaviour
    {
        [SerializeField]
        private NetworkRelayManager _relayManager;

        [SerializeField]
        private bool _showOverlay = true;

        private string _joinCodeInput = string.Empty;

        // Tự tìm NetworkRelayManager trên cùng GameObject nếu chưa gán qua Inspector.
        private void Awake()
        {
            if (_relayManager == null)
            {
                TryGetComponent(out _relayManager);
            }
        }

        // Vẽ khung UI test nhanh Host / nhập Join Code / Copy / Disconnect ở góc trên trái màn hình.
        private void OnGUI()
        {
            if (!_showOverlay)
            {
                return;
            }

            NetworkRelayManager manager = _relayManager ?? NetworkRelayManager.Instance;
            if (manager == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(16f, 16f, 280f, 220f), GUI.skin.box);
            GUILayout.Label("Co-op Online (Unity Relay)");

            bool isListening =
                NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

            if (!isListening)
            {
                GUI.enabled = !manager.IsBusy;

                if (GUILayout.Button("Host (Tao phong)"))
                {
                    _ = manager.StartHostWithRelayAsync();
                }

                GUILayout.Space(6f);
                GUILayout.Label("Nhap Join Code:");
                _joinCodeInput = GUILayout.TextField(_joinCodeInput, 12);

                if (GUILayout.Button("Join Room"))
                {
                    _ = manager.StartClientWithRelayAsync(_joinCodeInput);
                }

                GUI.enabled = true;
            }
            else
            {
                string role = NetworkManager.Singleton.IsHost ? "Host" : "Client";
                GUILayout.Label($"Trang thai: {role}");

                if (!string.IsNullOrEmpty(manager.CurrentJoinCode))
                {
                    GUILayout.Label($"Join Code: {manager.CurrentJoinCode}");
                    if (GUILayout.Button("Copy Join Code"))
                    {
                        GUIUtility.systemCopyBuffer = manager.CurrentJoinCode;
                    }
                }

                if (GUILayout.Button("Disconnect"))
                {
                    manager.Disconnect();
                }
            }

            if (!string.IsNullOrEmpty(manager.LastError))
            {
                GUILayout.Space(4f);
                GUILayout.Label($"Loi: {manager.LastError}");
            }

            GUILayout.EndArea();
        }
    }
}
