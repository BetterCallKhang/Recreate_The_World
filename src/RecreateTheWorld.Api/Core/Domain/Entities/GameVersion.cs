using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class GameVersion
{
    public Guid Id { get; set; }

    public string Version { get; set; } = null!;

    public string? ReleaseNotes { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<News> News { get; set; } = new List<News>();
}
