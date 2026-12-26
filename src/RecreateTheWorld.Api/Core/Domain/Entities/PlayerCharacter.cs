using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerCharacter
{
    public Guid Id { get; set; }

    public Guid PlayerSaveId { get; set; }

    public Guid CharacterId { get; set; }

    public int Level { get; set; }

    public int CurrentExp { get; set; }

    public int CurrentHp { get; set; }

    public int CurrentMana { get; set; }

    public int Gold { get; set; }

    public short LivesRemaining { get; set; }

    public short NgPlusCycle { get; set; }

    public bool IsBadEndLocked { get; set; }

    public string? CurrentSceneName { get; set; }

    public string? SpawnPointId { get; set; }

    public float PositionX { get; set; }

    public float PositionY { get; set; }

    public int PlayTimeSeconds { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Character Character { get; set; } = null!;

    public virtual ICollection<PlayerItem> PlayerItems { get; set; } = new List<PlayerItem>();

    public virtual PlayerSafe PlayerSave { get; set; } = null!;

    public virtual ICollection<PlayerSkill> PlayerSkills { get; set; } = new List<PlayerSkill>();
}
