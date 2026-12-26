namespace RecreateTheWorld.Api.Features.Inventory.DTOs;

public sealed record PlayerInventoryResponse
{
    public required Guid PlayerSaveId { get; init; }
    public required Guid PlayerCharacterId { get; init; }
    public Guid? EquippedWeaponItemId { get; init; }
    public Guid? EquippedArmorItemId { get; init; }
    public required IReadOnlyList<InventoryItemResponse> Items { get; init; }
}
