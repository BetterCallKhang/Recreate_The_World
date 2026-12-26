using System.ComponentModel.DataAnnotations;

namespace RecreateTheWorld.Api.Features.Inventory.DTOs;

public sealed record SyncInventoryRequest
{
    [Required]
    public required IReadOnlyList<SyncInventoryItemRequest> Items { get; init; }
}

public sealed record SyncInventoryItemRequest
{
    [Required]
    public required Guid ItemId { get; init; }

    [Range(1, int.MaxValue)]
    public required int Quantity { get; init; }

    public bool IsEquipped { get; init; }
}
