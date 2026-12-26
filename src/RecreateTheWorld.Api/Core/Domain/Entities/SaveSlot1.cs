using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class SaveSlot1
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public short SlotIndex { get; set; }

    public string? SaveName { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<PlayerQuest> PlayerQuests { get; set; } = new List<PlayerQuest>();

    public virtual ICollection<PlayerSafe> PlayerSaves { get; set; } = new List<PlayerSafe>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<WorldChapterProgress> WorldChapterProgresses { get; set; } = new List<WorldChapterProgress>();

    public virtual ICollection<WorldPortalUnlock> WorldPortalUnlocks { get; set; } = new List<WorldPortalUnlock>();
}
