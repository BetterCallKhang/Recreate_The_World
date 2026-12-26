using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Inventory.DTOs;
using RecreateTheWorld.Api.Features.Inventory.Repositories;
using RecreateTheWorld.Api.Features.Inventory.Services;

namespace RecreateTheWorld.Api.Tests.Features.Inventory.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class InventoryServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 30, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetInventoryAsync_ExistingCharacter_ReturnsItemsAndEquippedWeapon()
    {
        var userId = Guid.NewGuid();
        var saveId = Guid.NewGuid();
        Item swordItem = CreateWeaponItem(
            Guid.Parse("30000000-0000-0000-0000-000000000001"),
            "Kiếm Sắt Lính Mới",
            "COMMON",
            1,
            10
        );
        PlayerCharacter character = CreateCharacter(saveId, userId);
        var playerItem = new PlayerItem
        {
            Id = Guid.NewGuid(),
            PlayerCharacterId = character.Id,
            ItemId = swordItem.Id,
            Quantity = 1,
            Item = swordItem,
        };
        playerItem.PlayerWeapon = new PlayerWeapon
        {
            Id = Guid.NewGuid(),
            PlayerItemId = playerItem.Id,
            IsEquipped = true,
        };
        character.PlayerItems.Add(playerItem);

        var repository = new FakeInventoryRepository { Character = character };
        var service = new InventoryService(repository, new FixedTimeProvider(Now));

        PlayerInventoryResponse? response = await service.GetInventoryAsync(
            userId,
            saveId,
            CancellationToken.None
        );

        Assert.NotNull(response);
        Assert.Equal(saveId, response.PlayerSaveId);
        Assert.Equal(swordItem.Id, response.EquippedWeaponItemId);
        Assert.Single(response.Items);
        Assert.True(response.Items[0].IsEquipped);
        Assert.NotNull(response.Items[0].Weapon);
        Assert.Equal(10, response.Items[0].Weapon!.AttackBonus);
    }

    [Fact]
    public async Task SyncInventoryAsync_ReplaceEquippedWeapon_RemovesOldAndEquipsNew()
    {
        var userId = Guid.NewGuid();
        var saveId = Guid.NewGuid();
        Item oldSword = CreateWeaponItem(
            Guid.Parse("30000000-0000-0000-0000-000000000001"),
            "Kiếm Sắt Lính Mới",
            "COMMON",
            1,
            10
        );
        Item newSword = CreateWeaponItem(
            Guid.Parse("30000000-0000-0000-0000-000000000002"),
            "Kỷ Băng Hà",
            "LEGENDARY",
            30,
            45
        );

        PlayerCharacter character = CreateCharacter(saveId, userId);
        var existingItem = new PlayerItem
        {
            Id = Guid.NewGuid(),
            PlayerCharacterId = character.Id,
            ItemId = oldSword.Id,
            Quantity = 1,
            Item = oldSword,
        };
        existingItem.PlayerWeapon = new PlayerWeapon
        {
            Id = Guid.NewGuid(),
            PlayerItemId = existingItem.Id,
            IsEquipped = true,
        };
        character.PlayerItems.Add(existingItem);

        var repository = new FakeInventoryRepository
        {
            Character = character,
            Catalog = new Dictionary<Guid, Item> { [newSword.Id] = newSword },
        };
        var service = new InventoryService(repository, new FixedTimeProvider(Now));

        PlayerInventoryResponse? response = await service.SyncInventoryAsync(
            userId,
            saveId,
            new SyncInventoryRequest
            {
                Items =
                [
                    new SyncInventoryItemRequest
                    {
                        ItemId = newSword.Id,
                        Quantity = 1,
                        IsEquipped = true,
                    },
                ],
            },
            CancellationToken.None
        );

        Assert.NotNull(response);
        Assert.Equal(newSword.Id, response.EquippedWeaponItemId);
        Assert.Single(response.Items);
        Assert.Equal("Kỷ Băng Hà", response.Items[0].Name);
        Assert.Single(repository.RemovedItems);
        Assert.Single(repository.AddedItems);
        Assert.Equal(1, repository.SaveChangesCount);
    }

    [Fact]
    public async Task SyncInventoryAsync_MultipleWeaponsEquipped_ThrowsBadRequest()
    {
        var userId = Guid.NewGuid();
        var saveId = Guid.NewGuid();
        Item sword1 = CreateWeaponItem(Guid.NewGuid(), "Kiếm 1", "COMMON", 1, 10);
        Item sword2 = CreateWeaponItem(Guid.NewGuid(), "Kiếm 2", "LEGENDARY", 30, 45);

        var repository = new FakeInventoryRepository
        {
            Character = CreateCharacter(saveId, userId),
            Catalog = new Dictionary<Guid, Item>
            {
                [sword1.Id] = sword1,
                [sword2.Id] = sword2,
            },
        };
        var service = new InventoryService(repository, new FixedTimeProvider(Now));

        ApiException ex = await Assert.ThrowsAsync<ApiException>(() =>
            service.SyncInventoryAsync(
                userId,
                saveId,
                new SyncInventoryRequest
                {
                    Items =
                    [
                        new SyncInventoryItemRequest
                        {
                            ItemId = sword1.Id,
                            Quantity = 1,
                            IsEquipped = true,
                        },
                        new SyncInventoryItemRequest
                        {
                            ItemId = sword2.Id,
                            Quantity = 1,
                            IsEquipped = true,
                        },
                    ],
                },
                CancellationToken.None
            )
        );

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(ErrorCodes.ValidationInvalidRequest, ex.Code);
        Assert.Equal(0, repository.SaveChangesCount);
    }

    [Fact]
    public async Task SyncInventoryAsync_EquipNonEquipmentItem_ThrowsBadRequest()
    {
        var userId = Guid.NewGuid();
        var saveId = Guid.NewGuid();
        var material = new Item
        {
            Id = Guid.NewGuid(),
            Name = "Quặng Sắt",
            Category = "MATERIAL",
            BuyPrice = 10,
            SellPrice = 5,
            IsSellable = true,
        };

        var repository = new FakeInventoryRepository
        {
            Character = CreateCharacter(saveId, userId),
            Catalog = new Dictionary<Guid, Item> { [material.Id] = material },
        };
        var service = new InventoryService(repository, new FixedTimeProvider(Now));

        ApiException ex = await Assert.ThrowsAsync<ApiException>(() =>
            service.SyncInventoryAsync(
                userId,
                saveId,
                new SyncInventoryRequest
                {
                    Items =
                    [
                        new SyncInventoryItemRequest
                        {
                            ItemId = material.Id,
                            Quantity = 3,
                            IsEquipped = true,
                        },
                    ],
                },
                CancellationToken.None
            )
        );

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(ErrorCodes.ValidationInvalidRequest, ex.Code);
    }

    private static PlayerCharacter CreateCharacter(Guid saveId, Guid userId) =>
        new()
        {
            Id = Guid.NewGuid(),
            PlayerSaveId = saveId,
            CharacterId = Guid.NewGuid(),
            PlayerSave = new PlayerSafe { Id = saveId, UserId = userId },
        };

    private static Item CreateWeaponItem(
        Guid itemId,
        string name,
        string rarity,
        short requiredLevel,
        int attackBonus
    )
    {
        var item = new Item
        {
            Id = itemId,
            Name = name,
            Category = "WEAPON",
            BuyPrice = 100,
            SellPrice = 30,
            IsSellable = true,
        };
        item.Weapon = new Weapon
        {
            Id = Guid.NewGuid(),
            ItemId = itemId,
            Item = item,
            Rarity = rarity,
            RequiredLevel = requiredLevel,
            AttackBonus = attackBonus,
        };
        return item;
    }

    private sealed class FakeInventoryRepository : IInventoryRepository
    {
        public PlayerCharacter? Character { get; set; }
        public Dictionary<Guid, Item> Catalog { get; set; } = new();
        public List<PlayerItem> AddedItems { get; } = [];
        public List<PlayerItem> RemovedItems { get; } = [];
        public int SaveChangesCount { get; private set; }

        public Task<PlayerCharacter?> GetCharacterBySaveAndUserAsync(
            Guid playerSaveId,
            Guid userId,
            bool asNoTracking,
            CancellationToken cancellationToken
        ) => Task.FromResult(Character);

        public Task<Dictionary<Guid, Item>> GetItemsByIdsAsync(
            IReadOnlyCollection<Guid> itemIds,
            CancellationToken cancellationToken
        )
        {
            var matched = itemIds
                .Where(Catalog.ContainsKey)
                .ToDictionary(id => id, id => Catalog[id]);
            return Task.FromResult(matched);
        }

        public void AddPlayerItem(PlayerItem playerItem) => AddedItems.Add(playerItem);

        public void RemovePlayerItem(PlayerItem playerItem) => RemovedItems.Add(playerItem);

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
