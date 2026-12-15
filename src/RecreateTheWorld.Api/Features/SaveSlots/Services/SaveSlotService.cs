using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.SaveSlots.DTOs;
using RecreateTheWorld.Api.Features.SaveSlots.Repositories;

namespace RecreateTheWorld.Api.Features.SaveSlots.Services;

public sealed class SaveSlotService : ISaveSlotService
{
    private readonly ISaveSlotRepository _repository;
    private readonly TimeProvider _timeProvider;

    public SaveSlotService(ISaveSlotRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<SaveSlotResponse?> GetCurrentSaveAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        SaveSlot? slot = await _repository.GetPrimaryByUserIdAsync(userId, cancellationToken);
        return slot is null ? null : MapToResponse(slot, slot.Character);
    }

    public async Task<SaveSlotResponse> CreateOrUpdateSaveAsync(
        Guid userId,
        CreateSaveSlotRequest request,
        CancellationToken cancellationToken
    )
    {
        string normalizedClass = request.ClassName.Trim().ToLowerInvariant();
        Character? character = await _repository.GetCharacterByClassNameAsync(
            normalizedClass,
            cancellationToken
        );

        if (character is null)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationInvalidRequest,
                "Invalid character class",
                $"Không tìm thấy class nhân vật '{request.ClassName}'."
            );
        }

        DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
        SaveSlot? existing = await _repository.GetByUserAndSlotAsync(
            userId,
            request.SlotIndex,
            cancellationToken
        );

        if (existing is null)
        {
            var created = new SaveSlot
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CharacterId = character.Id,
                SlotIndex = request.SlotIndex,
                SaveName = string.IsNullOrWhiteSpace(request.SaveName)
                    ? character.Name
                    : request.SaveName.Trim(),
                Level = 1,
                CurrentHp = character.Hp,
                CurrentMana = character.Mana,
                CurrentAttack = character.Attack,
                CurrentDefense = character.Defense,
                Coins = 0,
                PlayTimeSeconds = 0,
                Payload = "{}",
                CreatedAt = now,
                UpdatedAt = now,
            };

            _repository.Add(created);
            await _repository.SaveChangesAsync(cancellationToken);
            return MapToResponse(created, character);
        }

        existing.CharacterId = character.Id;
        existing.SaveName = string.IsNullOrWhiteSpace(request.SaveName)
            ? character.Name
            : request.SaveName.Trim();
        existing.Level = 1;
        existing.CurrentHp = character.Hp;
        existing.CurrentMana = character.Mana;
        existing.CurrentAttack = character.Attack;
        existing.CurrentDefense = character.Defense;
        existing.UpdatedAt = now;

        await _repository.SaveChangesAsync(cancellationToken);
        return MapToResponse(existing, character);
    }

    private static SaveSlotResponse MapToResponse(SaveSlot slot, Character character) =>
        new()
        {
            Id = slot.Id,
            SlotIndex = slot.SlotIndex,
            CharacterId = character.Id,
            CharacterName = character.Name,
            ClassName = character.ClassName,
            Level = slot.Level,
            CurrentHp = slot.CurrentHp,
            CurrentMana = slot.CurrentMana,
            CurrentAttack = slot.CurrentAttack,
            CurrentDefense = slot.CurrentDefense,
            Coins = slot.Coins,
            PlayTimeSeconds = slot.PlayTimeSeconds,
            BaseHp = character.Hp,
            BaseMana = character.Mana,
            BaseAttack = character.Attack,
            AttackSpeed = character.AttackSpeed,
            BaseDefense = character.Defense,
            Speed = character.Speed,
            CriticalRate = character.CriticalRate,
            CriticalDamage = character.CriticalDamage,
        };
}
