using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Scene
{
    public Guid Id { get; set; }

    public Guid MapId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? SceneType { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual Map Map { get; set; } = null!;

    public virtual ICollection<Npc> Npcs { get; set; } = new List<Npc>();

    public virtual ICollection<Portal> PortalFromScenes { get; set; } = new List<Portal>();

    public virtual ICollection<Portal> PortalToScenes { get; set; } = new List<Portal>();

    public virtual ICollection<QuestObjective> QuestObjectives { get; set; } = new List<QuestObjective>();
}
