using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class QuestReward
{
    public Guid Id { get; set; }

    public Guid QuestId { get; set; }

    public Guid ItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual Quest Quest { get; set; } = null!;
}
