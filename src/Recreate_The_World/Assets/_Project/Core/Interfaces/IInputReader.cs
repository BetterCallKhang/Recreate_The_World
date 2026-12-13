using System;

namespace Game.Core.Interfaces
{
    /// <>
    /// Contract đọc input tập trung cho toàn bộ các module (Player, Combat, UI, Dialogue, Spectator).
    /// Các module chỉ nhận input qua interface này, không tự đọc phím trực tiếp.
    /// 
    public interface IInputReader
    {
        /// <>Trục di chuyển ngang (-1..1).
        float MoveX { get; }

        /// <>Trục di chuyển dọc (-1..1).
        float MoveY { get; }

        /// <>Tọa độ X của con trỏ chuột trên màn hình (dùng để tính hướng Aim).
        float AimScreenX { get; }

        /// <>Tọa độ Y của con trỏ chuột trên màn hình (dùng để tính hướng Aim).
        float AimScreenY { get; }

        /// <>True nếu Action Map Gameplay đang được bật.
        bool IsGameplayInputEnabled { get; }

        // Gameplay events
        event Action OnAttackPressed;
        event Action OnDashPressed;
        event Action<int> OnSkillPressed;
        event Action<int> OnQuickSlotPressed;
        event Action OnInteractPressed;
        event Action OnPausePressed;

        // UI events
        event Action OnUiSubmitPressed;
        event Action OnUiCancelPressed;

        // Dialogue events
        event Action OnDialogueAdvancePressed;
        event Action OnDialogueSkipPressed;
        event Action OnDialogueCancelPressed;

        // Spectator events
        event Action OnSpectatorPrevPressed;
        event Action OnSpectatorNextPressed;
        event Action OnSpectatorPausePressed;

        /// <>Bật độc quyền Action Map Gameplay (tắt 3 map còn lại).
        void EnableGameplayInput();

        /// <>Bật độc quyền Action Map UI (tắt 3 map còn lại, tránh click xuyên UI).
        void EnableUiInput();

        /// <>Bật độc quyền Action Map Dialogue (tắt 3 map còn lại).
        void EnableDialogueInput();

        /// <>Bật độc quyền Action Map Spectator (tắt 3 map còn lại).
        void EnableSpectatorInput();
    }
}
