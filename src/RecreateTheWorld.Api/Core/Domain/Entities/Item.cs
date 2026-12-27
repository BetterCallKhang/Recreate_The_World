using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class Item
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int BuyPrice { get; set; }

    public int SellPrice { get; set; }

    public bool IsSellable { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? SoldByNpcId { get; set; }

    public bool IsNpcSellable { get; set; }

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual Armor? Armor { get; set; }

    public virtual Consumable? Consumable { get; set; }

    public virtual ICollection<CraftingRecipe> CraftingRecipes { get; set; } = new List<CraftingRecipe>();

    public virtual ICollection<EnemyDropItem> EnemyDropItems { get; set; } = new List<EnemyDropItem>();

    public virtual ICollection<PlayerItem> PlayerItems { get; set; } = new List<PlayerItem>();

    public virtual ICollection<QuestObjective> QuestObjectives { get; set; } = new List<QuestObjective>();

    public virtual ICollection<QuestReward> QuestRewards { get; set; } = new List<QuestReward>();

    public virtual ICollection<RecipeItem> RecipeItems { get; set; } = new List<RecipeItem>();

    public virtual Npc? SoldByNpc { get; set; }

    public virtual Weapon? Weapon { get; set; }

    public virtual ICollection<WorldChapterProgress> WorldChapterProgresses { get; set; } = new List<WorldChapterProgress>();
}
