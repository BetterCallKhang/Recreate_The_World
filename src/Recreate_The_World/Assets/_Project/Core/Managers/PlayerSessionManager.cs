using System;
using System.Collections.Generic;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Managers
{
    /// <summary>
    /// Quản lý danh sách người chơi và chế độ chơi (SinglePlayer / Co-op) thuần C#.
    /// Các module như Player, UI, World đăng ký sự kiện từ lớp này để đồng bộ mà không phụ thuộc chéo nhau.
    /// </summary>
    public sealed class PlayerSessionManager
    {
        private readonly List<PlayerSessionInfo> _players = new List<PlayerSessionInfo>();

        /// <summary>Chế độ chơi hiện tại.</summary>
        public GameMode CurrentMode { get; private set; }

        /// <summary>Số lượng người chơi tối đa cho phép ở chế độ hiện tại.</summary>
        public int MaxPlayers { get; private set; }

        /// <summary>Danh sách người chơi hiện đang tham gia phiên.</summary>
        public IReadOnlyList<PlayerSessionInfo> Players => _players;

        /// <summary>Phát ra khi chế độ chơi thay đổi: (chế độ cũ, chế độ mới).</summary>
        public event Action<GameMode, GameMode> OnModeChanged;

        /// <summary>Phát ra khi có người chơi mới tham gia phiên.</summary>
        public event Action<PlayerSessionInfo> OnPlayerJoined;

        /// <summary>Phát ra khi có người chơi rời khỏi phiên.</summary>
        public event Action<PlayerSessionInfo> OnPlayerLeft;

        /// <summary>
        /// Khởi tạo trình quản lý phiên chơi với chế độ mặc định là SinglePlayer.
        /// </summary>
        public PlayerSessionManager(
            GameMode initialMode = GameMode.SinglePlayer,
            int maxCoopPlayers = 4
        )
        {
            SetMode(initialMode, maxCoopPlayers);
        }

        /// <summary>
        /// Chuyển đổi chế độ chơi giữa SinglePlayer và Co-op.
        /// Nếu chuyển sang SinglePlayer khi đang có nhiều hơn 1 người chơi, danh sách sẽ được xóa để đảm bảo hợp lệ.
        /// </summary>
        public void SetMode(GameMode mode, int maxCoopPlayers = 4)
        {
            GameMode previousMode = CurrentMode;
            CurrentMode = mode;
            MaxPlayers = mode == GameMode.SinglePlayer ? 1 : Math.Max(2, maxCoopPlayers);

            if (mode == GameMode.SinglePlayer && _players.Count > 1)
            {
                Clear();
            }

            if (previousMode != CurrentMode)
            {
                OnModeChanged?.Invoke(previousMode, CurrentMode);
            }
        }

        /// <summary>
        /// Thêm một người chơi vào phiên nếu chưa vượt quá MaxPlayers và chưa trùng PlayerId.
        /// </summary>
        /// <returns>True nếu thêm thành công, False nếu bị từ chối.</returns>
        public bool AddPlayer(
            int playerId,
            string displayName,
            bool isLocal = true,
            bool isHost = false
        )
        {
            if (_players.Count >= MaxPlayers || TryGetPlayer(playerId, out _))
            {
                return false;
            }

            var player = new PlayerSessionInfo(playerId, displayName, isLocal, isHost);
            _players.Add(player);
            OnPlayerJoined?.Invoke(player);
            return true;
        }

        /// <summary>
        /// Xóa người chơi khỏi phiên theo PlayerId.
        /// </summary>
        /// <returns>True nếu tìm thấy và xóa thành công.</returns>
        public bool RemovePlayer(int playerId)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i].PlayerId == playerId)
                {
                    PlayerSessionInfo removed = _players[i];
                    _players.RemoveAt(i);
                    OnPlayerLeft?.Invoke(removed);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Tìm thông tin người chơi theo PlayerId.
        /// </summary>
        public bool TryGetPlayer(int playerId, out PlayerSessionInfo player)
        {
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i].PlayerId == playerId)
                {
                    player = _players[i];
                    return true;
                }
            }

            player = null;
            return false;
        }

        /// <summary>
        /// Xóa toàn bộ người chơi khỏi phiên hiện tại.
        /// </summary>
        public void Clear()
        {
            for (int i = _players.Count - 1; i >= 0; i--)
            {
                PlayerSessionInfo removed = _players[i];
                _players.RemoveAt(i);
                OnPlayerLeft?.Invoke(removed);
            }
        }
    }
}
