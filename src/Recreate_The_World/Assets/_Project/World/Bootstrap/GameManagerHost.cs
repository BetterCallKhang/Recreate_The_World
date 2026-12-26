using System;
using Game.Core.Common.Enums;
using Game.Core.Managers;
using Game.World.Networking;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.World.Bootstrap
{
    ///
    /// Host MonoBehaviour ở tầng Unity (đặt trong BootstrapScene) giữ vòng đời cho GameManager thuần C#.
    /// Tồn tại xuyên suốt các scene (DontDestroyOnLoad) và ngăn tạo trùng lặp instance.
    ///
    public sealed class GameManagerHost : MonoBehaviour
    {
        [Header("Cấu hình khởi chạy")]
        [Tooltip("Trạng thái ban đầu sau khi khởi tạo xong.")]
        [SerializeField]
        private GameState _initialState = GameState.MainMenu;

        [Tooltip("Scene đầu tiên sẽ tự động nạp sau khi Bootstrap hoàn tất.")]
        [SerializeField]
        private string _firstSceneName = "MainMenuScene";

        [Tooltip("Scene gameplay mặc định khi gọi GameManager.StartGame().")]
        [SerializeField]
        private string _gameplaySceneName = "SampleScene";

        [Tooltip("Tự động nạp scene đầu tiên trong Start().")]
        [SerializeField]
        private bool _autoLoadFirstScene = true;

        [Header("Cấu hình phiên chơi")]
        [SerializeField]
        private GameMode _initialMode = GameMode.SinglePlayer;

        [SerializeField]
        private int _maxCoopPlayers = 3;

        [Header("Cấu hình API")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:5000";

        private bool _ownsGameManager;

        ///Instance duy nhất của GameManagerHost trong runtime.
        public static GameManagerHost Instance { get; private set; }

        ///
        /// Kiểm tra duplicate instance, giữ tồn tại qua các scene và khởi tạo GameManager.
        ///
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _ownsGameManager = true;
            DontDestroyOnLoad(gameObject);

            GameManager manager = GameManager.CreateInstance(
                sceneLoader: new UnitySceneLoader(),
                initialState: _initialState,
                gameplaySceneName: _gameplaySceneName,
                initialMode: _initialMode,
                maxCoopPlayers: _maxCoopPlayers
            );
            manager.RegisterWeaponApiClient(new WeaponApiClient(_apiBaseUrl));
            manager.OnGameStateChanged += HandleGameStateChanged;
            manager.Initialize();
            Time.timeScale = manager.TimeScale;
        }

        ///
        /// Kích hoạt GameManager.Start() và nạp scene đầu tiên (MainMenuScene) thông qua GameManager.
        ///
        private void Start()
        {
            if (!_ownsGameManager || GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.Start();

            if (
                _autoLoadFirstScene
                && !string.IsNullOrWhiteSpace(_firstSceneName)
                && !string.Equals(
                    SceneManager.GetActiveScene().name,
                    _gameplaySceneName,
                    StringComparison.Ordinal
                )
            )
            {
                GameManager.Instance.LoadScene(_firstSceneName);
            }
        }

        ///
        /// Chuyển tiếp nhịp Update sang GameManager.Tick.
        ///
        private void Update()
        {
            if (!_ownsGameManager || GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.Tick(Time.deltaTime);
        }

        ///
        /// Chuyển tiếp nhịp FixedUpdate sang GameManager.FixedTick.
        ///
        private void FixedUpdate()
        {
            if (!_ownsGameManager || GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.FixedTick(Time.fixedDeltaTime);
        }

        ///
        /// Chỉ reset GameManager khi chính Host đang giữ quyền sở hữu bị hủy.
        ///
        private void OnDestroy()
        {
            if (!_ownsGameManager)
            {
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }

            Time.timeScale = 1f;
            GameManager.ResetInstance();

            if (Instance == this)
            {
                Instance = null;
            }

            _ownsGameManager = false;
        }

        ///
        /// Đồng bộ Time.timeScale của Unity ngay khi trạng thái game thay đổi.
        ///
        private void HandleGameStateChanged(GameState previousState, GameState currentState)
        {
            if (GameManager.Instance != null)
            {
                Time.timeScale = GameManager.Instance.TimeScale;
            }
        }
    }
}
