using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.SaveSlots.DTOs;
using RecreateTheWorld.Api.Features.SaveSlots.Repositories;

namespace RecreateTheWorld.Api.Features.SaveSlots.Services;

public sealed class SaveSlotService : ISaveSlotService
{
    private const short DefaultLivesRemaining = 3;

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
        SaveSlot1? slot = await _repository.GetPrimaryByUserIdAsync(userId, cancellationToken);
        return slot is null ? null : TryMapToResponse(slot, userId);
    }

    public async Task<IReadOnlyList<SaveSlotResponse>> GetAllSavesAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        List<SaveSlot1> slots = await _repository.GetAllByUserIdAsync(userId, cancellationToken);
        var responses = new List<SaveSlotResponse>(slots.Count);

        foreach (SaveSlot1 slot in slots)
        {
            SaveSlotResponse? mapped = TryMapToResponse(slot, userId);
            if (mapped is not null)
            {
                responses.Add(mapped);
            }
        }

        return responses;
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
        string resolvedSaveName = string.IsNullOrWhiteSpace(request.SaveName)
            ? character.Name
            : request.SaveName.Trim();

        SaveSlot1? existing = await _repository.GetByUserAndSlotAsync(
            userId,
            request.SlotIndex,
            cancellationToken
        );

        if (existing is null)
        {
            var slotId = Guid.NewGuid();
            var playerSaveId = Guid.NewGuid();
            var playerCharacter = new PlayerCharacter
            {
                Id = Guid.NewGuid(),
                PlayerSaveId = playerSaveId,
                CharacterId = character.Id,
                Level = 1,
                CurrentExp = 0,
                CurrentHp = character.Hp,
                CurrentMana = character.Mana,
                Gold = 0,
                LivesRemaining = DefaultLivesRemaining,
                NgPlusCycle = 0,
                IsBadEndLocked = false,
                PlayTimeSeconds = 0,
                CreatedAt = now,
                UpdatedAt = now,
                Character = character,
            };

            var playerSave = new PlayerSafe
            {
                Id = playerSaveId,
                SaveSlotId = slotId,
                UserId = userId,
                CreatedAt = now,
                UpdatedAt = now,
                PlayerCharacter = playerCharacter,
            };

            var created = new SaveSlot1
            {
                Id = slotId,
                UserId = userId,
                SlotIndex = request.SlotIndex,
                SaveName = resolvedSaveName,
                CreatedAt = now,
                UpdatedAt = now,
                PlayerSaves = [playerSave],
            };

            _repository.Add(created);
            await _repository.SaveChangesAsync(cancellationToken);
            return MapToResponse(created, playerSave, playerCharacter, character);
        }

        existing.SaveName = resolvedSaveName;
        existing.UpdatedAt = now;

        PlayerSafe? ownerSave = existing.PlayerSaves.FirstOrDefault(ps => ps.UserId == userId);
        if (ownerSave is null)
        {
            ownerSave = new PlayerSafe
            {
                Id = Guid.NewGuid(),
                SaveSlotId = existing.Id,
                UserId = userId,
                CreatedAt = now,
                UpdatedAt = now,
            };
            existing.PlayerSaves.Add(ownerSave);
        }
        else
        {
            ownerSave.UpdatedAt = now;
        }

        PlayerCharacter? existingCharacter = ownerSave.PlayerCharacter;
        if (existingCharacter is null)
        {
            existingCharacter = new PlayerCharacter
            {
                Id = Guid.NewGuid(),
                PlayerSaveId = ownerSave.Id,
                CharacterId = character.Id,
                Level = 1,
                CurrentExp = 0,
                CurrentHp = character.Hp,
                CurrentMana = character.Mana,
                Gold = 0,
                LivesRemaining = DefaultLivesRemaining,
                NgPlusCycle = 0,
                IsBadEndLocked = false,
                PlayTimeSeconds = 0,
                CreatedAt = now,
                UpdatedAt = now,
                Character = character,
            };
            ownerSave.PlayerCharacter = existingCharacter;
        }
        else
        {
            existingCharacter.CharacterId = character.Id;
            existingCharacter.Character = character;
            existingCharacter.Level = 1;
            existingCharacter.CurrentExp = 0;
            existingCharacter.CurrentHp = character.Hp;
            existingCharacter.CurrentMana = character.Mana;
            existingCharacter.Gold = 0;
            existingCharacter.LivesRemaining = DefaultLivesRemaining;
            existingCharacter.PlayTimeSeconds = 0;
            existingCharacter.UpdatedAt = now;
        }

        await _repository.SaveChangesAsync(cancellationToken);
        return MapToResponse(existing, ownerSave, existingCharacter, character);
    }

    public async Task<bool> DeleteSaveAsync(
        Guid userId,
        Guid slotId,
        CancellationToken cancellationToken
    )
    {
        SaveSlot1? existing = await _repository.GetByIdAndUserAsync(
            slotId,
            userId,
            cancellationToken
        );
        if (existing is null)
        {
            return false;
        }

        _repository.Remove(existing);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static SaveSlotResponse? TryMapToResponse(SaveSlot1 slot, Guid userId)
    {
        PlayerSafe? ownerSave =
            slot.PlayerSaves.FirstOrDefault(ps => ps.UserId == userId)
            ?? slot.PlayerSaves.FirstOrDefault();

        if (ownerSave?.PlayerCharacter?.Character is null)
        {
            return null;
        }

        return MapToResponse(
            slot,
            ownerSave,
            ownerSave.PlayerCharacter,
            ownerSave.PlayerCharacter.Character
        );
    }

    private static SaveSlotResponse MapToResponse(
        SaveSlot1 slot,
        PlayerSafe playerSave,
        PlayerCharacter playerCharacter,
        Character character
    ) =>
        new()
        {
            Id = slot.Id,
            PlayerSaveId = playerSave.Id,
            PlayerCharacterId = playerCharacter.Id,
            SlotIndex = slot.SlotIndex,
            SaveName = slot.SaveName,
            CharacterId = character.Id,
            CharacterName = character.Name,
            ClassName = character.ClassName,
            Level = playerCharacter.Level,
            CurrentHp = playerCharacter.CurrentHp,
            CurrentMana = playerCharacter.CurrentMana,
            CurrentAttack = character.Attack,
            CurrentDefense = character.Defense,
            Coins = playerCharacter.Gold,
            PlayTimeSeconds = playerCharacter.PlayTimeSeconds,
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
