using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class EnemyDrop
{
    public Guid Id { get; set; }

    public Guid EnemyId { get; set; }

    public int GoldAmount { get; set; }

    public int ExpAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Enemy Enemy { get; set; } = null!;

    public virtual ICollection<EnemyDropItem> EnemyDropItems { get; set; } = new List<EnemyDropItem>();
}
