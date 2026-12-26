using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerSafe
{
    public Guid Id { get; set; }

    public Guid SaveSlotId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid UserId { get; set; }

    public virtual PlayerCharacter? PlayerCharacter { get; set; }

    public virtual SaveSlot1 SaveSlot { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
