namespace Game.Core.Common.Entities
{
    ///
    /// Thông tin định danh của một người chơi trong phiên chơi (SinglePlayer hoặc Co-op).
    ///
    public sealed class PlayerSessionInfo
    {
        /// Mã định danh duy nhất của người chơi trong phiên.
        public int PlayerId { get; }

        /// Tên hiển thị của người chơi.
        public string DisplayName { get; }

        /// Người chơi có điều khiển trên máy cục bộ hay không.
        public bool IsLocal { get; }

        /// Người chơi có phải là chủ phòng (Host) hay không.
        public bool IsHost { get; }

        ///
        /// Khởi tạo thông tin người chơi trong phiên.
        ///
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
