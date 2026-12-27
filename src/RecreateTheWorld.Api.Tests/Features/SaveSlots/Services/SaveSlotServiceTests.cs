using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.SaveSlots.DTOs;
using RecreateTheWorld.Api.Features.SaveSlots.Repositories;
using RecreateTheWorld.Api.Features.SaveSlots.Services;

namespace RecreateTheWorld.Api.Tests.Features.SaveSlots.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class SaveSlotServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetCurrentSaveAsync_ExistingSlot_ReturnsMappedResponse()
    {
        var userId = Guid.NewGuid();
        Character warrior = CreateWarrior();
        SaveSlot1 slot = CreateSaveSlotWithCharacter(
            userId,
            warrior,
            slotIndex: 1,
            saveName: "Raito",
            level: 5,
            currentHp: 264,
            currentMana: 120,
            gold: 500,
            playTimeSeconds: 360
        );
        var repository = new FakeSaveSlotRepository { PrimarySlot = slot };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        SaveSlotResponse? response = await service.GetCurrentSaveAsync(
            userId,
            CancellationToken.None
        );

        Assert.NotNull(response);
        Assert.Equal(slot.Id, response.Id);
        Assert.Equal(slot.PlayerSaves.First().Id, response.PlayerSaveId);
        Assert.Equal(slot.PlayerSaves.First().PlayerCharacter!.Id, response.PlayerCharacterId);
        Assert.Equal((short)1, response.SlotIndex);
        Assert.Equal("Raito", response.CharacterName);
        Assert.Equal("Warrior", response.ClassName);
        Assert.Equal(5, response.Level);
        Assert.Equal(264, response.CurrentHp);
        Assert.Equal(500, response.Coins);
        Assert.Equal(200, response.BaseHp);
        Assert.Equal(1.65m, response.AttackSpeed);
    }

    [Fact]
    public async Task GetCurrentSaveAsync_NoSlot_ReturnsNull()
    {
        var repository = new FakeSaveSlotRepository { PrimarySlot = null };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        SaveSlotResponse? response = await service.GetCurrentSaveAsync(
            Guid.NewGuid(),
            CancellationToken.None
        );

        Assert.Null(response);
    }

    [Fact]
    public async Task GetAllSavesAsync_MultipleSlots_ReturnsAllMappedSlots()
    {
        var userId = Guid.NewGuid();
        SaveSlot1 slot1 = CreateSaveSlotWithCharacter(userId, CreateWarrior(), 1, "Slot 1");
        SaveSlot1 slot2 = CreateSaveSlotWithCharacter(userId, CreateMage(), 2, "Slot 2");
        var repository = new FakeSaveSlotRepository { AllSlots = [slot1, slot2] };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        IReadOnlyList<SaveSlotResponse> responses = await service.GetAllSavesAsync(
            userId,
            CancellationToken.None
        );

        Assert.Equal(2, responses.Count);
        Assert.Equal("Warrior", responses[0].ClassName);
        Assert.Equal("Mage", responses[1].ClassName);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_NewSlotWithoutSaveName_CreatesSlotWithPlayerSaveAndCharacter()
    {
        var userId = Guid.NewGuid();
        Character warrior = CreateWarrior();
        var repository = new FakeSaveSlotRepository { MatchedCharacter = warrior };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        SaveSlotResponse response = await service.CreateOrUpdateSaveAsync(
            userId,
            new CreateSaveSlotRequest
            {
                ClassName = "  WARRIOR ",
                SlotIndex = 1,
                SaveName = "   ",
            },
            CancellationToken.None
        );

        Assert.Equal("warrior", repository.LastQueriedClassName);
        Assert.NotNull(repository.AddedSlot);
        Assert.Equal(userId, repository.AddedSlot.UserId);
        Assert.Equal("Raito", repository.AddedSlot.SaveName);
        Assert.Equal(Now.UtcDateTime, repository.AddedSlot.CreatedAt);
        Assert.Single(repository.AddedSlot.PlayerSaves);

        PlayerSafe createdSave = repository.AddedSlot.PlayerSaves.First();
        Assert.Equal(userId, createdSave.UserId);
        Assert.NotNull(createdSave.PlayerCharacter);
        Assert.Equal(warrior.Id, createdSave.PlayerCharacter.CharacterId);
        Assert.Equal(1, createdSave.PlayerCharacter.Level);
        Assert.Equal(200, createdSave.PlayerCharacter.CurrentHp);
        Assert.Equal(100, createdSave.PlayerCharacter.CurrentMana);
        Assert.Equal(1, repository.SaveChangesCallCount);

        Assert.Equal("Warrior", response.ClassName);
        Assert.Equal(200, response.BaseHp);
        Assert.Equal((short)1, response.SlotIndex);
        Assert.Equal(createdSave.Id, response.PlayerSaveId);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_NewSlotWithCustomSaveName_TrimsSaveName()
    {
        var userId = Guid.NewGuid();
        Character mage = CreateMage();
        var repository = new FakeSaveSlotRepository { MatchedCharacter = mage };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        await service.CreateOrUpdateSaveAsync(
            userId,
            new CreateSaveSlotRequest
            {
                ClassName = "Mage",
                SlotIndex = 2,
                SaveName = "  Slot Yuui  ",
            },
            CancellationToken.None
        );

        Assert.NotNull(repository.AddedSlot);
        Assert.Equal("Slot Yuui", repository.AddedSlot.SaveName);
        Assert.Equal((short)2, repository.AddedSlot.SlotIndex);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_ExistingSlot_OverwritesPlayerCharacterAndUpdatesTimestamp()
    {
        var userId = Guid.NewGuid();
        Character warrior = CreateWarrior();
        Character mage = CreateMage();
        SaveSlot1 existingSlot = CreateSaveSlotWithCharacter(
            userId,
            warrior,
            slotIndex: 1,
            saveName: "Old Save",
            level: 12,
            currentHp: 400,
            currentMana: 150,
            gold: 999,
            playTimeSeconds: 1200
        );
        existingSlot.CreatedAt = Now.AddDays(-2).UtcDateTime;
        existingSlot.UpdatedAt = Now.AddDays(-1).UtcDateTime;

        var repository = new FakeSaveSlotRepository
        {
            MatchedCharacter = mage,
            ExistingSlot = existingSlot,
        };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        SaveSlotResponse response = await service.CreateOrUpdateSaveAsync(
            userId,
            new CreateSaveSlotRequest
            {
                ClassName = "Mage",
                SlotIndex = 1,
                SaveName = "New Yuui Run",
            },
            CancellationToken.None
        );

        Assert.Null(repository.AddedSlot);
        Assert.Equal(1, repository.SaveChangesCallCount);
        Assert.Equal("New Yuui Run", existingSlot.SaveName);
        Assert.Equal(Now.UtcDateTime, existingSlot.UpdatedAt);

        PlayerCharacter updatedChar = existingSlot.PlayerSaves.First().PlayerCharacter!;
        Assert.Equal(mage.Id, updatedChar.CharacterId);
        Assert.Equal(1, updatedChar.Level);
        Assert.Equal(100, updatedChar.CurrentHp);
        Assert.Equal(200, updatedChar.CurrentMana);
        Assert.Equal(0, updatedChar.Gold);

        Assert.Equal(existingSlot.Id, response.Id);
        Assert.Equal("Mage", response.ClassName);
        Assert.Equal("Yuui", response.CharacterName);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_UnknownClassName_ThrowsValidationApiException()
    {
        var repository = new FakeSaveSlotRepository { MatchedCharacter = null };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        ApiException exception = await Assert.ThrowsAsync<ApiException>(() =>
            service.CreateOrUpdateSaveAsync(
                Guid.NewGuid(),
                new CreateSaveSlotRequest { ClassName = "Paladin", SlotIndex = 1 },
                CancellationToken.None
            )
        );

        Assert.Equal(400, exception.StatusCode);
        Assert.Equal(ErrorCodes.ValidationInvalidRequest, exception.Code);
        Assert.Null(repository.AddedSlot);
        Assert.Equal(0, repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task DeleteSaveAsync_ExistingSlot_RemovesAndReturnsTrue()
    {
        var userId = Guid.NewGuid();
        SaveSlot1 slot = CreateSaveSlotWithCharacter(userId, CreateWarrior(), 1, "To Delete");
        var repository = new FakeSaveSlotRepository { SlotById = slot };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        bool deleted = await service.DeleteSaveAsync(userId, slot.Id, CancellationToken.None);

        Assert.True(deleted);
        Assert.Same(slot, repository.RemovedSlot);
        Assert.Equal(1, repository.SaveChangesCallCount);
    }

    private static SaveSlot1 CreateSaveSlotWithCharacter(
        Guid userId,
        Character character,
        short slotIndex,
        string saveName,
        int level = 1,
        int? currentHp = null,
        int? currentMana = null,
        int gold = 0,
        int playTimeSeconds = 0
    )
    {
        var slotId = Guid.NewGuid();
        var playerSaveId = Guid.NewGuid();
        var playerCharacter = new PlayerCharacter
        {
            Id = Guid.NewGuid(),
            PlayerSaveId = playerSaveId,
            CharacterId = character.Id,
            Character = character,
            Level = level,
            CurrentHp = currentHp ?? character.Hp,
            CurrentMana = currentMana ?? character.Mana,
            Gold = gold,
            PlayTimeSeconds = playTimeSeconds,
            LivesRemaining = 3,
            CreatedAt = Now.UtcDateTime,
            UpdatedAt = Now.UtcDateTime,
        };
        var playerSave = new PlayerSafe
        {
            Id = playerSaveId,
            SaveSlotId = slotId,
            UserId = userId,
            PlayerCharacter = playerCharacter,
            CreatedAt = Now.UtcDateTime,
            UpdatedAt = Now.UtcDateTime,
        };
        return new SaveSlot1
        {
            Id = slotId,
            UserId = userId,
            SlotIndex = slotIndex,
            SaveName = saveName,
            CreatedAt = Now.UtcDateTime,
            UpdatedAt = Now.UtcDateTime,
            PlayerSaves = [playerSave],
        };
    }

    private static Character CreateWarrior() =>
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Raito",
            ClassName = "Warrior",
            Hp = 200,
            Mana = 100,
            Attack = 15,
            AttackSpeed = 1.65m,
            Defense = 150,
            Speed = 10,
            CriticalRate = 10m,
            CriticalDamage = 150m,
            CreatedAt = Now.UtcDateTime,
        };

    private static Character CreateMage() =>
        new()
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Yuui",
            ClassName = "Mage",
            Hp = 100,
            Mana = 200,
            Attack = 25,
            AttackSpeed = 0.50m,
            Defense = 60,
            Speed = 8,
            CriticalRate = 0m,
            CriticalDamage = 150m,
            CreatedAt = Now.UtcDateTime,
        };

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class FakeSaveSlotRepository : ISaveSlotRepository
    {
        public SaveSlot1? PrimarySlot { get; init; }

        public List<SaveSlot1> AllSlots { get; init; } = [];

        public SaveSlot1? SlotById { get; init; }

        public SaveSlot1? ExistingSlot { get; init; }

        public Character? MatchedCharacter { get; init; }

        public string? LastQueriedClassName { get; private set; }

        public SaveSlot1? AddedSlot { get; private set; }

        public SaveSlot1? RemovedSlot { get; private set; }

        public int SaveChangesCallCount { get; private set; }

        public Task<SaveSlot1?> GetPrimaryByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken
        ) => Task.FromResult(PrimarySlot);

        public Task<List<SaveSlot1>> GetAllByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken
        ) => Task.FromResult(AllSlots);

        public Task<SaveSlot1?> GetByIdAndUserAsync(
            Guid slotId,
            Guid userId,
            CancellationToken cancellationToken
        ) => Task.FromResult(SlotById);

        public Task<SaveSlot1?> GetByUserAndSlotAsync(
            Guid userId,
            short slotIndex,
            CancellationToken cancellationToken
        ) => Task.FromResult(ExistingSlot);

        public Task<Character?> GetCharacterByClassNameAsync(
            string normalizedClassName,
            CancellationToken cancellationToken
        )
        {
            LastQueriedClassName = normalizedClassName;
            return Task.FromResult(MatchedCharacter);
        }

        public void Add(SaveSlot1 saveSlot)
        {
            AddedSlot = saveSlot;
        }

        public void Remove(SaveSlot1 saveSlot)
        {
            RemovedSlot = saveSlot;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }
    }
}
