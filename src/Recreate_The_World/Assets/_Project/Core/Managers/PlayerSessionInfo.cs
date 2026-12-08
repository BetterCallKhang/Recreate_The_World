namespace Game.Core.Managers
{
    /// <summary>
    /// Thông tin định danh của một người chơi trong phiên chơi (SinglePlayer hoặc Co-op).
    /// </summary>
    public sealed class PlayerSessionInfo
    {
        /// <summary>Mã định danh duy nhất của người chơi trong phiên.</summary>
        public int PlayerId { get; }

        /// <summary>Tên hiển thị của người chơi.</summary>
        public string DisplayName { get; }

        /// <summary>Người chơi có điều khiển trên máy cục bộ hay không.</summary>
        public bool IsLocal { get; }

        /// <summary>Người chơi có phải là chủ phòng (Host) hay không.</summary>
        public bool IsHost { get; }

        /// <summary>
        /// Khởi tạo thông tin người chơi trong phiên.
        /// </summary>
        public PlayerSessionInfo(
            int playerId,
            string displayName,
            bool isLocal = true,
            bool isHost = false
        )
        {
            PlayerId = playerId;
            DisplayName = string.IsNullOrWhiteSpace(displayName)
                ? $"Player {playerId}"
                : displayName;
            IsLocal = isLocal;
            IsHost = isHost;
        }
    }
}
