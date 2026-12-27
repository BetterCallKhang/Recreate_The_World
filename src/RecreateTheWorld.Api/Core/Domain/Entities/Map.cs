using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Map
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public short? ChapterNo { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual Enemy? Enemy { get; set; }

    public virtual ICollection<Scene> Scenes { get; set; } = new List<Scene>();

    public virtual ICollection<WorldChapterProgress> WorldChapterProgresses { get; set; } = new List<WorldChapterProgress>();
}
