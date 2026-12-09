using System;

namespace Game.Core.Events
{
    ///
    /// Kênh sự kiện trung tâm (Event Bus) giúp các module (Player, Enemy, UI, Quest)
    /// giao tiếp với nhau chỉ bằng 1 dòng code mà không cần tham chiếu trực tiếp.
    ///
    public static class GameEventBus
    {
        ///  Phát ra khi người chơi tử trận: (playerId, số mạng còn lại).
        public static event Action<int, int> OnPlayerDeath;

        ///  Phát ra khi quái vật bị tiêu diệt: (enemyId, expThưởng, goldThưởng).
        public static event Action<string, int, int> OnEnemyDeath;

        ///  Phát ra khi hoàn thành nhiệm vụ: (questId).
        public static event Action<string> OnQuestComplete;

        ///  Phát ra khi nhặt vật phẩm: (itemId, số lượng).
        public static event Action<string, int> OnItemCollected;

        ///  Phát ra khi nhân vật lên cấp: (playerId, levelMới).
        public static event Action<int, int> OnLevelUp;

        ///  Phát ra khi Boss xuất hiện: (bossId).
        public static event Action<string> OnBossSpawn;

        ///  Phát ra khi máu thay đổi: (entityId, máuHiệnTại, máuTốiĐa).
        public static event Action<string, float, float> OnHealthChanged;

        public static void PublishPlayerDeath(int playerId, int livesRemaining) =>
            OnPlayerDeath?.Invoke(playerId, livesRemaining);

        public static void PublishEnemyDeath(string enemyId, int expReward, int goldReward) =>
            OnEnemyDeath?.Invoke(enemyId, expReward, goldReward);

        public static void PublishQuestComplete(string questId) => OnQuestComplete?.Invoke(questId);

        public static void PublishItemCollected(string itemId, int quantity) =>
            OnItemCollected?.Invoke(itemId, quantity);

        public static void PublishLevelUp(int playerId, int newLevel) =>
            OnLevelUp?.Invoke(playerId, newLevel);

        public static void PublishBossSpawn(string bossId) => OnBossSpawn?.Invoke(bossId);

        public static void PublishHealthChanged(string entityId, float currentHp, float maxHp) =>
            OnHealthChanged?.Invoke(entityId, currentHp, maxHp);
    }
}
