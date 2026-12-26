using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerQuest
{
    public Guid Id { get; set; }

    public Guid SaveSlotId { get; set; }

    public Guid QuestId { get; set; }

    public string Status { get; set; } = null!;

    public bool IsPinned { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<PlayerQuestObjective> PlayerQuestObjectives { get; set; } = new List<PlayerQuestObjective>();

    public virtual Quest Quest { get; set; } = null!;

    public virtual SaveSlot1 SaveSlot { get; set; } = null!;
}
