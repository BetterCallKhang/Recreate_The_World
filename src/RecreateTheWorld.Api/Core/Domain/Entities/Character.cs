using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Character
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string ClassName { get; set; } = null!;

    public int Hp { get; set; }

    public int Mana { get; set; }

    public int Attack { get; set; }

    public decimal AttackSpeed { get; set; }

    public int Defense { get; set; }

    public int Speed { get; set; }

    public decimal CriticalRate { get; set; }

    public decimal CriticalDamage { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int ManaGen { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual ICollection<PlayerCharacter> PlayerCharacters { get; set; } = new List<PlayerCharacter>();

    public virtual ICollection<SaveSlot> SaveSlots { get; set; } = new List<SaveSlot>();

    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
