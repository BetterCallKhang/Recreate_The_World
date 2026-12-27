using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Quest
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string QuestType { get; set; } = null!;

    public Guid? NpcGiverId { get; set; }

    public int ExpReward { get; set; }

    public int GoldReward { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual Npc? NpcGiver { get; set; }

    public virtual ICollection<PlayerQuest> PlayerQuests { get; set; } = new List<PlayerQuest>();

    public virtual ICollection<QuestObjective> QuestObjectives { get; set; } = new List<QuestObjective>();

    public virtual ICollection<QuestReward> QuestRewards { get; set; } = new List<QuestReward>();
}
