using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class PlayerSkill
{
    public Guid Id { get; set; }

    public Guid PlayerCharacterId { get; set; }

    public Guid SkillId { get; set; }

    public short? EquippedSlot { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual PlayerCharacter PlayerCharacter { get; set; } = null!;

    public virtual Skill Skill { get; set; } = null!;
}
