using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerItem
{
    public Guid Id { get; set; }

    public Guid PlayerCharacterId { get; set; }

    public Guid ItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual PlayerArmor? PlayerArmor { get; set; }

    public virtual PlayerCharacter PlayerCharacter { get; set; } = null!;

    public virtual PlayerConsumable? PlayerConsumable { get; set; }

    public virtual PlayerWeapon? PlayerWeapon { get; set; }
}
