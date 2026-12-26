using RecreateTheWorld.Api.Features.Items.DTOs;

namespace RecreateTheWorld.Api.Features.Inventory.DTOs;

public sealed record InventoryItemResponse
{
    public required Guid PlayerItemId { get; init; }
    public required Guid ItemId { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public string? Description { get; init; }
    public string? ImageUrl { get; init; }
    public required int Quantity { get; init; }
    public required bool IsEquipped { get; init; }
    public required int BuyPrice { get; init; }
    public required int SellPrice { get; init; }
    public required bool IsSellable { get; init; }
    public WeaponDetailResponse? Weapon { get; init; }
}
