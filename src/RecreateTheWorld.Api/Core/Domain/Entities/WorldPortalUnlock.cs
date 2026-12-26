using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class WorldPortalUnlock
{
    public Guid Id { get; set; }

    public Guid SaveSlotId { get; set; }

    public Guid PortalId { get; set; }

    public DateTime UnlockedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Portal Portal { get; set; } = null!;

    public virtual SaveSlot1 SaveSlot { get; set; } = null!;
}
