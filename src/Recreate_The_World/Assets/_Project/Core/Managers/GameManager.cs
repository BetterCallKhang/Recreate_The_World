using System;
using Game.Core.Common.Enums;
using Game.Core.Interfaces;
using Game.Core.Services;

namespace Game.Core.Managers
{
    /// Điều phối vòng đời tổng thể, trạng thái game và phiên chơi (SinglePlayer / Co-op) thuần C#.
    /// Không phụ thuộc engine và không chứa logic gameplay chi tiết của Player, Enemy hay World.

    public sealed class GameManager
    {
        private readonly GameStateMachine _stateMachine;
        private readonly PlayerSessionManager _sessionManager;
        private readonly ISceneLoader _sceneLoader;
        private readonly GameState _initialState;
        private readonly string _gameplaySceneName;
        private bool _isInitialized;
        private bool _isStarted;

        /// Instance duy nhất của GameManager (Singleton).

        public static GameManager Instance { get; private set; }

        /// Trạng thái hiện tại của game.

        public GameState CurrentState => _stateMachine.CurrentState;

        /// Trình quản lý phiên người chơi (chơi đơn hoặc Co-op).

        public PlayerSessionManager SessionManager => _sessionManager;

        /// Trình đọc input tập trung do tầng Unity đăng ký.
        public IInputReader InputReader { get; private set; }

        // Client API vũ khí do tầng World/Infrastructure đăng ký để gameplay không tự gọi HTTP.
        public IWeaponApiClient WeaponApiClient { get; private set; }

        // Class nhân vật người chơi đã chọn cho lượt chơi hiện tại.
        public CharacterClass SelectedCharacterClass =>
            CharacterSelectionSession.Instance.SelectedClass;

        /// Tỉ lệ thời gian hiện tại (1 = bình thường, 0 = tạm dừng).

        public float TimeScale { get; private set; } = 1f;

        /// Sự kiện phát ra khi trạng thái game thay đổi: (trạng thái cũ, trạng thái mới).

        public event Action<GameState, GameState> OnGameStateChanged;

        private GameManager(
            ISceneLoader sceneLoader,
            GameState initialState,
            string gameplaySceneName,
            GameMode initialMode,
            int maxCoopPlayers
        )
        {
            _sceneLoader = sceneLoader;
            _initialState = initialState;
            _gameplaySceneName = string.IsNullOrWhiteSpace(gameplaySceneName)
                ? "SampleScene"
                : gameplaySceneName;
            _stateMachine = new GameStateMachine(GameState.Boot);
            _sessionManager = new PlayerSessionManager(initialMode, maxCoopPlayers);
            _stateMachine.OnStateChanged += HandleStateChanged;
        }

        /// Tạo mới và gán Singleton Instance nếu chưa tồn tại.
        /// Tránh tạo nhiều GameManager instance cùng lúc.

        /// <returns>Instance duy nhất hiện có (nếu đã tồn tại sẽ trả về Instance cũ).</returns>
        public static GameManager CreateInstance(
            ISceneLoader sceneLoader = null,
            GameState initialState = GameState.MainMenu,
            string gameplaySceneName = "SampleScene",
            GameMode initialMode = GameMode.SinglePlayer,
            int maxCoopPlayers = 4
        )
        {
            if (Instance != null)
            {
                return Instance;
            }

            Instance = new GameManager(
                sceneLoader,
                initialState,
                gameplaySceneName,
                initialMode,
                maxCoopPlayers
            );
            return Instance;
        }

        /// Hủy Singleton Instance hiện tại (dùng khi tắt game hoặc reset giữa các unit test).

        public static void ResetInstance()
        {
            if (Instance == null)
            {
                return;
            }

            Instance.Shutdown();
            Instance = null;
        }

        /// Khởi tạo nội bộ của GameManager (tương đương giai đoạn Awake).
        /// Chạy trước Start() để đảm bảo trạng thái và session đã sẵn sàng.

        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            TimeScale = 1f;
        }

        /// Chạy một lần sau Initialize() (tương đương giai đoạn Start).
        /// Chuyển game từ trạng thái Boot sang trạng thái khởi đầu (_initialState).

        public void Start()
        {
            if (_isStarted)
            {
                return;
            }

            if (!_isInitialized)
            {
                Initialize();
            }

            _isStarted = true;
            ChangeState(_initialState);
        }

        /// Cập nhật điều phối theo từng frame (tương đương Update).
        /// Không chứa logic gameplay chi tiết của Player, Enemy hay World.

        public void Tick(float deltaTime)
        {
            // Dành cho điều phối cấp hệ thống theo frame nếu cần; không đặt logic Player/Enemy/World.
        }

        /// Cập nhật theo chu kỳ vật lý cố định (tương đương FixedUpdate).
        /// Không xử lý vật lý trực tiếp của Player, Enemy hay World.


        public void FixedTick(float fixedDeltaTime)
        {
            // Không đặt logic vật lý của Player, Enemy hay World trong GameManager.
        }

        /// Dọn dẹp tài nguyên và hủy đăng ký sự kiện khi GameManager kết thúc vòng đời.

        /// Đăng ký hoặc hủy đăng ký IInputReader tập trung từ tầng Unity.
        public void RegisterInputReader(IInputReader inputReader)
        {
            InputReader = inputReader;
        }

        // Đăng ký hoặc hủy đăng ký IWeaponApiClient từ tầng Unity (Game.World).
        public void RegisterWeaponApiClient(IWeaponApiClient weaponApiClient)
        {
            WeaponApiClient = weaponApiClient;
        }

        private void Shutdown()
        {
            _stateMachine.OnStateChanged -= HandleStateChanged;
            _sessionManager.Clear();
            InputReader = null;
            WeaponApiClient = null;
            _isInitialized = false;
            _isStarted = false;
        }

        /// Chuyển đổi trạng thái game sang trạng thái mới.

        public bool ChangeState(GameState nextState)
        {
            return _stateMachine.ChangeState(nextState);
        }

        /// Tạm dừng game (chỉ hợp lệ khi đang Playing) và đưa TimeScale về 0.

        public bool PauseGame()
        {
            if (_stateMachine.Pause())
            {
                TimeScale = 0f;
                return true;
            }

            return false;
        }

        /// Tiếp tục game từ trạng thái Paused và khôi phục TimeScale về 1.

        public bool ResumeGame()
        {
            if (_stateMachine.Resume())
            {
                TimeScale = 1f;
                return true;
            }

            return false;
        }

        // Lưu class nhân vật người chơi đã chọn trước khi vào scene gameplay.
        public void SelectCharacterClass(CharacterClass characterClass)
        {
            CharacterSelectionSession.Instance.SelectClass(characterClass);
        }

        /// Bắt đầu lượt chơi mới: khôi phục TimeScale, chuyển sang Playing và nạp scene gameplay mặc định.

        public void StartGame()
        {
            TimeScale = 1f;
            ChangeState(GameState.Playing);
            LoadScene(_gameplaySceneName);
        }

        /// Yêu cầu nạp scene theo tên thông qua ISceneLoader.

        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return;
            }

            _sceneLoader?.LoadScene(sceneName);
        }

        /// Chuyển tiếp sự kiện thay đổi trạng thái từ GameStateMachine ra ngoài.

        private void HandleStateChanged(GameState previousState, GameState currentState)
        {
            TimeScale = currentState == GameState.Paused ? 0f : 1f;
            OnGameStateChanged?.Invoke(previousState, currentState);
        }
    }
}
