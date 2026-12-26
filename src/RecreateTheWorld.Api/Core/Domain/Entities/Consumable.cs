using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Consumable
{
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public int HpRestore { get; set; }

    public int ManaRestore { get; set; }

    public decimal HpRestorePercent { get; set; }

    public decimal ManaRestorePercent { get; set; }

    public decimal HpBuffPercent { get; set; }

    public decimal ManaBuffPercent { get; set; }

    public decimal AttackBuffPercent { get; set; }

    public decimal AttackSpeedBuffPercent { get; set; }

    public decimal DefenseBuffPercent { get; set; }

    public decimal SpeedBuffPercent { get; set; }

    public decimal CriticalRateBuffPercent { get; set; }

    public decimal CriticalDamageBuffPercent { get; set; }

    public int DurationSeconds { get; set; }

    public string? EffectDescription { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Item Item { get; set; } = null!;
}
