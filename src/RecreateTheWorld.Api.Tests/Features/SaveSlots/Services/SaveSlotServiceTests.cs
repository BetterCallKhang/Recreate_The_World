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
        var warrior = CreateWarrior();
        var slot = new SaveSlot
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CharacterId = warrior.Id,
            Character = warrior,
            SlotIndex = 1,
            SaveName = "Raito",
            Level = 5,
            CurrentHp = 264,
            CurrentMana = 120,
            CurrentAttack = 19,
            CurrentDefense = 180,
            Coins = 500,
            PlayTimeSeconds = 360,
            Payload = "{}",
            CreatedAt = Now.UtcDateTime,
            UpdatedAt = Now.UtcDateTime,
        };
        var repository = new FakeSaveSlotRepository { PrimarySlot = slot };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        var response = await service.GetCurrentSaveAsync(userId, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal(slot.Id, response.Id);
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

        var response = await service.GetCurrentSaveAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(response);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_NewSlotWithoutSaveName_CreatesSlotWithCharacterBaseStats()
    {
        var userId = Guid.NewGuid();
        var warrior = CreateWarrior();
        var repository = new FakeSaveSlotRepository { MatchedCharacter = warrior };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        var response = await service.CreateOrUpdateSaveAsync(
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
        Assert.Equal(warrior.Id, repository.AddedSlot.CharacterId);
        Assert.Equal("Raito", repository.AddedSlot.SaveName);
        Assert.Equal(1, repository.AddedSlot.Level);
        Assert.Equal(200, repository.AddedSlot.CurrentHp);
        Assert.Equal(100, repository.AddedSlot.CurrentMana);
        Assert.Equal(15, repository.AddedSlot.CurrentAttack);
        Assert.Equal(150, repository.AddedSlot.CurrentDefense);
        Assert.Equal(Now.UtcDateTime, repository.AddedSlot.CreatedAt);
        Assert.Equal(1, repository.SaveChangesCallCount);

        Assert.Equal("Warrior", response.ClassName);
        Assert.Equal(200, response.BaseHp);
        Assert.Equal((short)1, response.SlotIndex);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_NewSlotWithCustomSaveName_TrimsSaveName()
    {
        var userId = Guid.NewGuid();
        var mage = CreateMage();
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
    public async Task CreateOrUpdateSaveAsync_ExistingSlot_OverwritesCharacterAndUpdatesTimestamp()
    {
        var userId = Guid.NewGuid();
        var warrior = CreateWarrior();
        var mage = CreateMage();
        var existingSlot = new SaveSlot
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CharacterId = warrior.Id,
            Character = warrior,
            SlotIndex = 1,
            SaveName = "Old Save",
            Level = 12,
            CurrentHp = 400,
            CurrentMana = 150,
            CurrentAttack = 40,
            CurrentDefense = 200,
            Coins = 999,
            PlayTimeSeconds = 1200,
            Payload = "{}",
            CreatedAt = Now.AddDays(-2).UtcDateTime,
            UpdatedAt = Now.AddDays(-1).UtcDateTime,
        };
        var repository = new FakeSaveSlotRepository
        {
            MatchedCharacter = mage,
            ExistingSlot = existingSlot,
        };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        var response = await service.CreateOrUpdateSaveAsync(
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
        Assert.Equal(mage.Id, existingSlot.CharacterId);
        Assert.Equal("New Yuui Run", existingSlot.SaveName);
        Assert.Equal(1, existingSlot.Level);
        Assert.Equal(100, existingSlot.CurrentHp);
        Assert.Equal(200, existingSlot.CurrentMana);
        Assert.Equal(25, existingSlot.CurrentAttack);
        Assert.Equal(60, existingSlot.CurrentDefense);
        Assert.Equal(Now.UtcDateTime, existingSlot.UpdatedAt);

        Assert.Equal(existingSlot.Id, response.Id);
        Assert.Equal("Mage", response.ClassName);
        Assert.Equal("Yuui", response.CharacterName);
    }

    [Fact]
    public async Task CreateOrUpdateSaveAsync_UnknownClassName_ThrowsValidationApiException()
    {
        var repository = new FakeSaveSlotRepository { MatchedCharacter = null };
        var service = new SaveSlotService(repository, new FixedTimeProvider(Now));

        var exception = await Assert.ThrowsAsync<ApiException>(
            () =>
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

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;

        public FixedTimeProvider(DateTimeOffset now)
        {
            _now = now;
        }

        public override DateTimeOffset GetUtcNow() => _now;
    }

    private sealed class FakeSaveSlotRepository : ISaveSlotRepository
    {
        public SaveSlot? PrimarySlot { get; init; }

        public SaveSlot? ExistingSlot { get; init; }

        public Character? MatchedCharacter { get; init; }

        public string? LastQueriedClassName { get; private set; }

        public SaveSlot? AddedSlot { get; private set; }

        public int SaveChangesCallCount { get; private set; }

        public Task<SaveSlot?> GetPrimaryByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken
        ) => Task.FromResult(PrimarySlot);

        public Task<SaveSlot?> GetByUserAndSlotAsync(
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

        public void Add(SaveSlot saveSlot)
        {
            AddedSlot = saveSlot;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }
    }
}
