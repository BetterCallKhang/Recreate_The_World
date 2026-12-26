using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Portal
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public Guid FromSceneId { get; set; }

    public Guid ToSceneId { get; set; }

    public float? ToPositionX { get; set; }

    public float? ToPositionY { get; set; }

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Scene FromScene { get; set; } = null!;

    public virtual Scene ToScene { get; set; } = null!;

    public virtual ICollection<WorldPortalUnlock> WorldPortalUnlocks { get; set; } = new List<WorldPortalUnlock>();
}
