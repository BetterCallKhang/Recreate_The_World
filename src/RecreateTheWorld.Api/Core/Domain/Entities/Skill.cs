using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Skill
{
    public Guid Id { get; set; }

    public Guid CharacterId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string Element { get; set; } = null!;

    public int ManaCost { get; set; }

    public decimal CooldownSeconds { get; set; }

    public decimal DamageMultiplier { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual Character Character { get; set; } = null!;

    public virtual ICollection<PlayerSkill> PlayerSkills { get; set; } = new List<PlayerSkill>();
}
