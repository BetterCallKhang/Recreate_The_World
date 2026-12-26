using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class EnemyDropItem
{
    public Guid Id { get; set; }

    public Guid EnemyDropId { get; set; }

    public Guid ItemId { get; set; }

    public decimal DropChance { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual EnemyDrop EnemyDrop { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
