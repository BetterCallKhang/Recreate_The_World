using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Enemy
{
    public Guid Id { get; set; }

    public Guid MapId { get; set; }

    public string Name { get; set; } = null!;

    public string EnemyType { get; set; } = null!;

    public int Hp { get; set; }

    public int Attack { get; set; }

    public decimal AttackSpeed { get; set; }

    public int Defense { get; set; }

    public int MovementSpeed { get; set; }

    public string Element { get; set; } = null!;

    public short ElementResistance { get; set; }

    public string? Behavior { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual EnemyDrop? EnemyDrop { get; set; }

    public virtual Map Map { get; set; } = null!;

    public virtual ICollection<QuestObjective> QuestObjectives { get; set; } = new List<QuestObjective>();

    public virtual ICollection<WorldChapterProgress> WorldChapterProgresses { get; set; } = new List<WorldChapterProgress>();
}
