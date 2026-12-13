using System;
using Game.Core.Common.Enums;

namespace Game.Core.Managers
{
    /// Quản lý trạng thái game thuần C# (không phụ thuộc UnityEngine) để có thể unit test nhanh bằng EditMode.

    public sealed class GameStateMachine
    {
        // Trạng thái hiện tại của game.

        public GameState CurrentState { get; private set; }

        // Trạng thái trước đó của game, hữu ích khi cần khôi phục từ Paused.

        public GameState PreviousState { get; private set; }

        // Sự kiện phát ra mỗi khi trạng thái game thay đổi: (trạng thái cũ, trạng thái mới).

        public event Action<GameState, GameState> OnStateChanged;

        // Khởi tạo state machine với trạng thái mặc định là Boot.

        /// <param name="initialState">Trạng thái khởi đầu.</param>
        public GameStateMachine(GameState initialState = GameState.Boot)
        {
            CurrentState = initialState;
            PreviousState = initialState;
        }

        // Chuyển sang trạng thái mới nếu khác trạng thái hiện tại và hợp lệ.

        /// <param name="nextState">Trạng thái muốn chuyển tới.</param>
        /// <returns>True nếu chuyển trạng thái thành công, False nếu bị bỏ qua.</returns>
        public bool ChangeState(GameState nextState)
        {
            if (CurrentState == nextState || !IsValidTransition(CurrentState, nextState))
            {
                return false;
            }

            PreviousState = CurrentState;
            CurrentState = nextState;
            OnStateChanged?.Invoke(PreviousState, CurrentState);
            return true;
        }

        /// <summary>
        /// Kiểm tra quy tắc chuyển trạng thái hợp lệ (ví dụ không cho Boot/MainMenu/GameOver -> Paused).
        /// </summary>
        public static bool IsValidTransition(GameState from, GameState to)
        {
            return from switch
            {
                GameState.Boot => to == GameState.MainMenu || to == GameState.Playing,
                GameState.MainMenu => to == GameState.Playing,
                GameState.Playing => to == GameState.Paused
                    || to == GameState.GameOver
                    || to == GameState.MainMenu,
                GameState.Paused => to == GameState.Playing || to == GameState.MainMenu,
                GameState.GameOver => to == GameState.MainMenu || to == GameState.Playing,
                _ => false,
            };
        }

        /// Tạm dừng game nếu đang ở trạng thái Playing.

        /// <returns>True nếu tạm dừng thành công.</returns>
        public bool Pause()
        {
            if (CurrentState != GameState.Playing)
            {
                return false;
            }

            return ChangeState(GameState.Paused);
        }

        /// Tiếp tục game nếu đang ở trạng thái Paused.

        /// <returns>True nếu tiếp tục thành công.</returns>
        public bool Resume()
        {
            if (CurrentState != GameState.Paused)
            {
                return false;
            }

            return ChangeState(GameState.Playing);
        }
    }
}
