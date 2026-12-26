using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class User
{
    public Guid Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public int? BestClearTimeSeconds { get; set; }

    public short HighestNgPlusCycle { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    public virtual ICollection<Guide> Guides { get; set; } = new List<Guide>();

    public virtual ICollection<News> News { get; set; } = new List<News>();

    public virtual ICollection<PlayerSafe> PlayerSaves { get; set; } = new List<PlayerSafe>();

    public virtual ICollection<SaveSlot1> SaveSlot1s { get; set; } = new List<SaveSlot1>();

    public virtual ICollection<SaveSlot> SaveSlots { get; set; } = new List<SaveSlot>();
}
