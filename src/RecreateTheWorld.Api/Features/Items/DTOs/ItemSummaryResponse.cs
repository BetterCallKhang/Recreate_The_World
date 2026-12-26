namespace RecreateTheWorld.Api.Features.Items.DTOs;

public sealed record ItemSummaryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ImageUrl { get; init; }
    public int BuyPrice { get; init; }
    public int SellPrice { get; init; }
    public bool IsSellable { get; init; }
    public WeaponDetailResponse? Weapon { get; init; }
}
