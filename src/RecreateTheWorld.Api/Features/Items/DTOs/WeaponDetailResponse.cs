namespace RecreateTheWorld.Api.Features.Items.DTOs;

public sealed record WeaponDetailResponse
{
    public Guid Id { get; init; }
    public Guid ItemId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Rarity { get; init; } = string.Empty;
    public int RequiredLevel { get; init; }
    public int AttackBonus { get; init; }
    public decimal AttackSpeedBonus { get; init; }
    public decimal AttackRange { get; init; }
    public decimal CriticalRateBonus { get; init; }
    public decimal CriticalDamageBonus { get; init; }
    public int ManaBonus { get; init; }
    public decimal ManaRegenBonus { get; init; }
    public int BuyPrice { get; init; }
    public int SellPrice { get; init; }
    public string? PassiveEffect { get; init; }
}
