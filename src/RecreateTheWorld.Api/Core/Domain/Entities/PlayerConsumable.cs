using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerConsumable
{
    public Guid Id { get; set; }

    public Guid PlayerItemId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public short? EquippedSlot { get; set; }

    public virtual PlayerItem PlayerItem { get; set; } = null!;
}
