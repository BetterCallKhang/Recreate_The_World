namespace RecreateTheWorld.Api.Features.Characters.DTOs;

public sealed record CharacterSummaryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ClassName { get; init; } = string.Empty;
    public string? Description { get; init; }

    public int Hp { get; init; }
    public int Mana { get; init; }
    public int Attack { get; init; }
    public decimal AttackSpeed { get; init; }
    public int Defense { get; init; }
    public int Speed { get; init; }
    public decimal CriticalRate { get; init; }
    public decimal CriticalDamage { get; init; }
    public int ManaGen { get; init; }
}
