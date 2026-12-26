using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerQuestObjective
{
    public Guid Id { get; set; }

    public Guid PlayerQuestId { get; set; }

    public Guid QuestObjectiveId { get; set; }

    public int CurrentQuantity { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual PlayerQuest PlayerQuest { get; set; } = null!;

    public virtual QuestObjective QuestObjective { get; set; } = null!;
}
