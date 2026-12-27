using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Weapon
{
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public string Rarity { get; set; } = null!;

    public short RequiredLevel { get; set; }

    public int AttackBonus { get; set; }

    public decimal AttackSpeedBonus { get; set; }

    public decimal AttackRange { get; set; }

    public decimal CriticalRateBonus { get; set; }

    public decimal CriticalDamageBonus { get; set; }

    public int ManaBonus { get; set; }

    public decimal ManaRegenBonus { get; set; }

    public string? PassiveEffect { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public string ClassName { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
