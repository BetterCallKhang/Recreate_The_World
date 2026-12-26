using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Items.Repositories;
using RecreateTheWorld.Api.Features.Items.Services;

namespace RecreateTheWorld.Api.Tests.Features.Items.Services;

[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class ItemServiceTests
{
    [Fact]
    public async Task GetWeaponByItemIdAsync_ExistingStarterSword_ReturnsMappedWeaponStats()
    {
        var itemId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        var weaponId = Guid.Parse("31000000-0000-0000-0000-000000000001");
        var item = new Item
        {
            Id = itemId,
            Name = "Kiếm Sắt Lính Mới",
            Category = "WEAPON",
            Description = "Vũ khí khởi đầu của Chiến binh (Raito).",
            BuyPrice = 100,
            SellPrice = 30,
            IsSellable = true,
        };
        var weapon = new Weapon
        {
            Id = weaponId,
            ItemId = itemId,
            Item = item,
            Rarity = "COMMON",
            RequiredLevel = 1,
            AttackBonus = 10,
            AttackSpeedBonus = 0.00m,
            AttackRange = 0.00m,
            CriticalRateBonus = 0.00m,
            CriticalDamageBonus = 0.00m,
            ManaBonus = 0,
            ManaRegenBonus = 0.00m,
            PassiveEffect = null,
        };
        item.Weapon = weapon;

        var repository = new FakeItemRepository { WeaponByItemId = weapon };
        var service = new ItemService(repository);

        var response = await service.GetWeaponByItemIdAsync(itemId, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal(weaponId, response.Id);
        Assert.Equal(itemId, response.ItemId);
        Assert.Equal("Kiếm Sắt Lính Mới", response.Name);
        Assert.Equal("COMMON", response.Rarity);
        Assert.Equal(1, response.RequiredLevel);
        Assert.Equal(10, response.AttackBonus);
        Assert.Equal(0.00m, response.AttackRange);
        Assert.Equal(100, response.BuyPrice);
        Assert.Equal(30, response.SellPrice);
    }

    [Fact]
    public async Task GetWeaponByItemIdAsync_MissingWeapon_ReturnsNull()
    {
        var repository = new FakeItemRepository { WeaponByItemId = null };
        var service = new ItemService(repository);

        var response = await service.GetWeaponByItemIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(response);
    }

    [Fact]
    public async Task GetAllAsync_ForwardsFiltersAndMapsWeaponDetails()
    {
        var itemId = Guid.NewGuid();
        var item = new Item
        {
            Id = itemId,
            Name = "Kiếm Sắt Lính Mới",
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
            Rarity = "COMMON",
            RequiredLevel = 1,
            AttackBonus = 10,
            AttackRange = 1.60m,
        };

        var repository = new FakeItemRepository { Items = [item] };
        var service = new ItemService(repository);

        var results = await service.GetAllAsync("WEAPON", "COMMON", CancellationToken.None);

        Assert.Equal("WEAPON", repository.LastCategory);
        Assert.Equal("COMMON", repository.LastRarity);
        Assert.Single(results);
        Assert.NotNull(results[0].Weapon);
        Assert.Equal(10, results[0].Weapon!.AttackBonus);
    }

    private sealed class FakeItemRepository : IItemRepository
    {
        public List<Item> Items { get; set; } = [];
        public Weapon? WeaponByItemId { get; set; }
        public string? LastCategory { get; private set; }
        public string? LastRarity { get; private set; }

        public Task<List<Item>> GetAllAsync(
            string? category,
            string? rarity,
            CancellationToken cancellationToken
        )
        {
            LastCategory = category;
            LastRarity = rarity;
            return Task.FromResult(Items);
        }

        public Task<Weapon?> GetWeaponByItemIdAsync(
            Guid itemId,
            CancellationToken cancellationToken
        ) => Task.FromResult(WeaponByItemId);
    }
}
