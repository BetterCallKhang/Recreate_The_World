namespace Game.Core.Common.Enums
{
    /// Các trạng thái cơ bản trong vòng đời của game.

    public enum GameState
    {
        /// Trạng thái khởi tạo ban đầu khi game vừa mở.
        Boot = 0,

        /// Trạng thái ở màn hình chính (Main Menu).
        MainMenu = 1,

        /// Trạng thái đang chơi game (Gameplay).
        Playing = 2,

        /// Trạng thái tạm dừng game (Pause).
        Paused = 3,

        /// Trạng thái kết thúc lượt chơi (Game Over).
        GameOver = 4,
    }
}
