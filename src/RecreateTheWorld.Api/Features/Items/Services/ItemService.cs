using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Items.DTOs;
using RecreateTheWorld.Api.Features.Items.Repositories;

namespace RecreateTheWorld.Api.Features.Items.Services;

public sealed class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ItemSummaryResponse>> GetAllAsync(
        string? category,
        string? rarity,
        CancellationToken cancellationToken
    )
    {
        List<Item> items = await _repository.GetAllAsync(category, rarity, cancellationToken);
        return items.Select(MapToItemSummary).ToList();
    }

    public async Task<WeaponDetailResponse?> GetWeaponByItemIdAsync(
        Guid itemId,
        CancellationToken cancellationToken
    )
    {
        Weapon? weapon = await _repository.GetWeaponByItemIdAsync(itemId, cancellationToken);
        return weapon is null ? null : MapToWeaponDetail(weapon, weapon.Item);
    }

    private static ItemSummaryResponse MapToItemSummary(Item item) =>
        new()
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Description = item.Description,
            ImageUrl = item.ImageUrl,
            BuyPrice = item.BuyPrice,
            SellPrice = item.SellPrice,
            IsSellable = item.IsSellable,
            Weapon = item.Weapon is null ? null : MapToWeaponDetail(item.Weapon, item),
        };

    private static WeaponDetailResponse MapToWeaponDetail(Weapon weapon, Item item) =>
        new()
        {
            Id = weapon.Id,
            ItemId = weapon.ItemId,
            Name = item.Name,
            Description = item.Description,
            Rarity = weapon.Rarity,
            RequiredLevel = weapon.RequiredLevel,
            AttackBonus = weapon.AttackBonus,
            AttackSpeedBonus = weapon.AttackSpeedBonus,
            AttackRange = weapon.AttackRange,
            CriticalRateBonus = weapon.CriticalRateBonus,
            CriticalDamageBonus = weapon.CriticalDamageBonus,
            ManaBonus = weapon.ManaBonus,
            ManaRegenBonus = weapon.ManaRegenBonus,
            BuyPrice = item.BuyPrice,
            SellPrice = item.SellPrice,
            PassiveEffect = weapon.PassiveEffect,
        };
}
