using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class CraftingRecipe
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid ResultItemId { get; set; }

    public int ResultQuantity { get; set; }

    public int GoldCost { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string CraftType { get; set; } = null!;

    public bool IsActive { get; set; }

    public string Code { get; set; } = null!;

    public virtual ICollection<RecipeItem> RecipeItems { get; set; } = new List<RecipeItem>();

    public virtual Item ResultItem { get; set; } = null!;
}
