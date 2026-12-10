namespace Game.Core.Common.Enums
{
    ///
    /// Chế độ chơi của game: chơi đơn hoặc chơi phối hợp (Co-op).
    ///
    public enum GameMode
    {
        ///  Chế độ chơi đơn (tối đa 1 người chơi).
        SinglePlayer = 0,

        ///  Chế độ chơi phối hợp nhiều người (Co-op).
        Coop = 1,
    }
}
