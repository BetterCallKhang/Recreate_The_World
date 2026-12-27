using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Npc
{
    public Guid Id { get; set; }

    public Guid SceneId { get; set; }

    public string Name { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string? Description { get; set; }

    public string? DefaultDialogue { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual ICollection<QuestObjective> QuestObjectives { get; set; } = new List<QuestObjective>();

    public virtual ICollection<Quest> Quests { get; set; } = new List<Quest>();

    public virtual Scene Scene { get; set; } = null!;
}
