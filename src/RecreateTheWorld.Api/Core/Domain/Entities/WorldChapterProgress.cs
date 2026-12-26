using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class WorldChapterProgress
{
    public Guid Id { get; set; }

    public Guid SaveSlotId { get; set; }

    public Guid MapId { get; set; }

    public Guid? BossEnemyId { get; set; }

    public DateTime? BossDefeatedAt { get; set; }

    public Guid? RuneItemId { get; set; }

    public DateTime? RuneCollectedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Enemy? BossEnemy { get; set; }

    public virtual Map Map { get; set; } = null!;

    public virtual Item? RuneItem { get; set; }

    public virtual SaveSlot1 SaveSlot { get; set; } = null!;
}
