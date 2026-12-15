using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class SaveSlot
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid CharacterId { get; set; }

    public short SlotIndex { get; set; }

    public string? SaveName { get; set; }

    public int Level { get; set; }

    public int CurrentHp { get; set; }

    public int CurrentMana { get; set; }

    public int CurrentAttack { get; set; }

    public int CurrentDefense { get; set; }

    public int Coins { get; set; }

    public int PlayTimeSeconds { get; set; }

    public string Payload { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Character Character { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
