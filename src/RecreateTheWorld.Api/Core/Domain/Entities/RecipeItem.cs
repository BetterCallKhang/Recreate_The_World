using System;
using System.Collections.Generic;

namespace RecreateTheWorld.Api.Core.Domain.Entities;

public partial class RecipeItem
{
    public Guid Id { get; set; }

    public Guid CraftingRecipeId { get; set; }

    public Guid ItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual CraftingRecipe CraftingRecipe { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
