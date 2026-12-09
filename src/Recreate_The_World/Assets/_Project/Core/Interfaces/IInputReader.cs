using System;

namespace Game.Core.Interfaces
{
    ///
    /// Contract đọc input tập trung cho toàn bộ các module (Player, Combat, UI).
    /// Các module chỉ nhận input qua interface này, không tự đọc phím trực tiếp.
    ///
    public interface IInputReader
    {
        ///  Trục di chuyển ngang (-1..1).
        float MoveX { get; }

        ///  Trục di chuyển dọc (-1..1).
        float MoveY { get; }

        ///  Tọa độ X của con trỏ chuột trên màn hình (dùng để tính hướng Aim).
        float AimScreenX { get; }

        ///  Tọa độ Y của con trỏ chuột trên màn hình (dùng để tính hướng Aim).
        float AimScreenY { get; }

        ///  True nếu Action Map Gameplay đang được bật.
        bool IsGameplayInputEnabled { get; }

        ///  Phát ra khi bấm tấn công (Chuột trái) và không bị UI che.
        event Action OnAttackPressed;

        ///  Phát ra khi bấm lướt/né (Space).
        event Action OnDashPressed;

        ///  Phát ra khi bấm kỹ năng (1, 2, 3).
        event Action<int> OnSkillPressed;

        ///  Phát ra khi bấm ô thuốc nhanh (1 = Q, 2 = E).
        event Action<int> OnQuickSlotPressed;

        ///  Phát ra khi bấm tương tác (F).
        event Action OnInteractPressed;

        ///  Phát ra khi bấm Esc ở chế độ Gameplay (mở Pause / Inventory).
        event Action OnPausePressed;

        ///  Phát ra khi bấm Esc ở chế độ UI (đóng modal / quay lại Gameplay).
        event Action OnUiCancelPressed;

        ///  Bật Action Map Gameplay và tắt Action Map UI.
        void EnableGameplayInput();

        ///  Khóa Action Map Gameplay và bật Action Map UI (tránh click xuyên UI).
        void EnableUiInput();
    }
}
