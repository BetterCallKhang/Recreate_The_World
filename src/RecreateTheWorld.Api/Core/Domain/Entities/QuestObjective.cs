using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class QuestObjective
{
    public Guid Id { get; set; }

    public Guid QuestId { get; set; }

    public string? Description { get; set; }

    public int TargetQuantity { get; set; }

    public Guid? TargetItemId { get; set; }

    public Guid? TargetEnemyId { get; set; }

    public Guid? TargetNpcId { get; set; }

    public Guid? TargetSceneId { get; set; }

    public short SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<PlayerQuestObjective> PlayerQuestObjectives { get; set; } = new List<PlayerQuestObjective>();

    public virtual Quest Quest { get; set; } = null!;

    public virtual Enemy? TargetEnemy { get; set; }

    public virtual Item? TargetItem { get; set; }

    public virtual Npc? TargetNpc { get; set; }

    public virtual Scene? TargetScene { get; set; }
}
