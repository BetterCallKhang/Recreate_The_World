using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerWeapon
{
    public Guid Id { get; set; }

    public Guid PlayerItemId { get; set; }

    public bool IsEquipped { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual PlayerItem PlayerItem { get; set; } = null!;
}
