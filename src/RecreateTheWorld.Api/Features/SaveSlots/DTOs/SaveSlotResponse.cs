namespace RecreateTheWorld.Api.Features.SaveSlots.DTOs;

public sealed record SaveSlotResponse
{
    public required Guid Id { get; init; }
    public required Guid PlayerSaveId { get; init; }
    public required Guid PlayerCharacterId { get; init; }
    public required short SlotIndex { get; init; }
    public string? SaveName { get; init; }
    public required Guid CharacterId { get; init; }
    public required string CharacterName { get; init; }
    public required string ClassName { get; init; }
    public required int Level { get; init; }
    public required int CurrentHp { get; init; }
    public required int CurrentMana { get; init; }
    public required int CurrentAttack { get; init; }
    public required int CurrentDefense { get; init; }
    public required int Coins { get; init; }
    public required int PlayTimeSeconds { get; init; }
    public required int BaseHp { get; init; }
    public required int BaseMana { get; init; }
    public required int BaseAttack { get; init; }
    public required decimal AttackSpeed { get; init; }
    public required int BaseDefense { get; init; }
    public required int Speed { get; init; }
    public required decimal CriticalRate { get; init; }
    public required decimal CriticalDamage { get; init; }
}
