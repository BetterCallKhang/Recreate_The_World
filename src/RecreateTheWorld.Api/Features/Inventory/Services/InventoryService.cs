using RecreateTheWorld.Api.Core.Common.Constants;
using RecreateTheWorld.Api.Core.Common.Exceptions;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Inventory.DTOs;
using RecreateTheWorld.Api.Features.Inventory.Repositories;
using RecreateTheWorld.Api.Features.Items.DTOs;

namespace RecreateTheWorld.Api.Features.Inventory.Services;

public sealed class InventoryService : IInventoryService
{
    private const string CategoryWeapon = "WEAPON";
    private const string CategoryArmor = "ARMOR";
    private const string CategoryConsumable = "CONSUMABLE";

    private readonly IInventoryRepository _repository;
    private readonly TimeProvider _timeProvider;

    public InventoryService(IInventoryRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<PlayerInventoryResponse?> GetInventoryAsync(
        Guid userId,
        Guid playerSaveId,
        CancellationToken cancellationToken
    )
    {
        PlayerCharacter? character = await _repository.GetCharacterBySaveAndUserAsync(
            playerSaveId,
            userId,
            asNoTracking: true,
            cancellationToken
        );

        return character is null ? null : MapToInventoryResponse(character);
    }

    public async Task<PlayerInventoryResponse?> SyncInventoryAsync(
        Guid userId,
        Guid playerSaveId,
        SyncInventoryRequest request,
        CancellationToken cancellationToken
    )
    {
        PlayerCharacter? character = await _repository.GetCharacterBySaveAndUserAsync(
            playerSaveId,
            userId,
            asNoTracking: false,
            cancellationToken
        );

        if (character is null)
        {
            return null;
        }

        IReadOnlyList<SyncInventoryItemRequest> incoming = request.Items ?? [];
        ValidateIncomingDuplicatesAndQuantities(incoming);

        HashSet<Guid> requestedIds = incoming.Select(i => i.ItemId).ToHashSet();
        Dictionary<Guid, Item> catalogById = await _repository.GetItemsByIdsAsync(
            requestedIds,
            cancellationToken
        );

        ValidateCatalogAndEquipmentRules(incoming, catalogById);

        DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
        Dictionary<Guid, PlayerItem> existingByItemId = character.PlayerItems.ToDictionary(pi =>
            pi.ItemId
        );

        foreach (PlayerItem existing in character.PlayerItems.ToList())
        {
            if (!requestedIds.Contains(existing.ItemId))
            {
                character.PlayerItems.Remove(existing);
                _repository.RemovePlayerItem(existing);
            }
        }

        foreach (SyncInventoryItemRequest entry in incoming)
        {
            Item catalogItem = catalogById[entry.ItemId];
            if (existingByItemId.TryGetValue(entry.ItemId, out PlayerItem? existing))
            {
                existing.Quantity = entry.Quantity;
                existing.UpdatedAt = now;
                EnsureSubTypeRecord(existing, catalogItem.Category, entry.IsEquipped, now);
            }
            else
            {
                var created = new PlayerItem
                {
                    Id = Guid.NewGuid(),
                    PlayerCharacterId = character.Id,
                    ItemId = entry.ItemId,
                    Quantity = entry.Quantity,
                    CreatedAt = now,
                    UpdatedAt = now,
                    Item = catalogItem,
                };
                EnsureSubTypeRecord(created, catalogItem.Category, entry.IsEquipped, now);
                character.PlayerItems.Add(created);
                _repository.AddPlayerItem(created);
            }
        }

        await _repository.SaveChangesAsync(cancellationToken);
        return MapToInventoryResponse(character);
    }

    private static void ValidateIncomingDuplicatesAndQuantities(
        IReadOnlyList<SyncInventoryItemRequest> incoming
    )
    {
        var seen = new HashSet<Guid>();
        foreach (SyncInventoryItemRequest entry in incoming)
        {
            if (entry.Quantity <= 0)
            {
                throw new ApiException(
                    StatusCodes.Status400BadRequest,
                    ErrorCodes.ValidationInvalidRequest,
                    "Invalid item quantity",
                    $"Số lượng của item '{entry.ItemId}' phải lớn hơn 0."
                );
            }

            if (!seen.Add(entry.ItemId))
            {
                throw new ApiException(
                    StatusCodes.Status400BadRequest,
                    ErrorCodes.ValidationInvalidRequest,
                    "Duplicate item in inventory",
                    $"Item '{entry.ItemId}' bị trùng lặp trong danh sách đồng bộ."
                );
            }
        }
    }

    private static void ValidateCatalogAndEquipmentRules(
        IReadOnlyList<SyncInventoryItemRequest> incoming,
        Dictionary<Guid, Item> catalogById
    )
    {
        int equippedWeaponCount = 0;
        int equippedArmorCount = 0;

        foreach (SyncInventoryItemRequest entry in incoming)
        {
            if (!catalogById.TryGetValue(entry.ItemId, out Item? catalogItem))
            {
                throw new ApiException(
                    StatusCodes.Status400BadRequest,
                    ErrorCodes.ValidationInvalidRequest,
                    "Unknown item",
                    $"Không tìm thấy item '{entry.ItemId}' trong hệ thống."
                );
            }

            if (!entry.IsEquipped)
            {
                continue;
            }

            if (string.Equals(catalogItem.Category, CategoryWeapon, StringComparison.Ordinal))
            {
                equippedWeaponCount++;
            }
            else if (string.Equals(catalogItem.Category, CategoryArmor, StringComparison.Ordinal))
            {
                equippedArmorCount++;
            }
            else
            {
                throw new ApiException(
                    StatusCodes.Status400BadRequest,
                    ErrorCodes.ValidationInvalidRequest,
                    "Item cannot be equipped",
                    $"Item '{catalogItem.Name}' thuộc loại '{catalogItem.Category}' không thể trang bị."
                );
            }
        }

        if (equippedWeaponCount > 1)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationInvalidRequest,
                "Multiple weapons equipped",
                "Mỗi nhân vật chỉ được trang bị tối đa 1 vũ khí cùng lúc."
            );
        }

        if (equippedArmorCount > 1)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationInvalidRequest,
                "Multiple armors equipped",
                "Mỗi nhân vật chỉ được mặc tối đa 1 bộ giáp cùng lúc."
            );
        }
    }

    private static void EnsureSubTypeRecord(
        PlayerItem playerItem,
        string category,
        bool isEquipped,
        DateTime now
    )
    {
        if (string.Equals(category, CategoryWeapon, StringComparison.Ordinal))
        {
            if (playerItem.PlayerWeapon is null)
            {
                playerItem.PlayerWeapon = new PlayerWeapon
                {
                    Id = Guid.NewGuid(),
                    PlayerItemId = playerItem.Id,
                    IsEquipped = isEquipped,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
            }
            else
            {
                playerItem.PlayerWeapon.IsEquipped = isEquipped;
                playerItem.PlayerWeapon.UpdatedAt = now;
            }
        }
        else if (string.Equals(category, CategoryArmor, StringComparison.Ordinal))
        {
            if (playerItem.PlayerArmor is null)
            {
                playerItem.PlayerArmor = new PlayerArmor
                {
                    Id = Guid.NewGuid(),
                    PlayerItemId = playerItem.Id,
                    IsEquipped = isEquipped,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
            }
            else
            {
                playerItem.PlayerArmor.IsEquipped = isEquipped;
                playerItem.PlayerArmor.UpdatedAt = now;
            }
        }
        else if (string.Equals(category, CategoryConsumable, StringComparison.Ordinal))
        {
            playerItem.PlayerConsumable ??= new PlayerConsumable
            {
                Id = Guid.NewGuid(),
                PlayerItemId = playerItem.Id,
                CreatedAt = now,
                UpdatedAt = now,
            };
        }
    }

    private static PlayerInventoryResponse MapToInventoryResponse(PlayerCharacter character)
    {
        List<InventoryItemResponse> mappedItems = character
            .PlayerItems.OrderBy(pi => pi.Item.Category)
            .ThenBy(pi => pi.Item.Name)
            .Select(pi =>
            {
                bool isEquipped =
                    (pi.PlayerWeapon?.IsEquipped ?? false) || (pi.PlayerArmor?.IsEquipped ?? false);

                WeaponDetailResponse? weaponDetail =
                    pi.Item.Weapon is null
                        ? null
                        : new WeaponDetailResponse
                        {
                            Id = pi.Item.Weapon.Id,
                            ItemId = pi.Item.Id,
                            Name = pi.Item.Name,
                            Description = pi.Item.Description,
                            Rarity = pi.Item.Weapon.Rarity,
                            RequiredLevel = pi.Item.Weapon.RequiredLevel,
                            AttackBonus = pi.Item.Weapon.AttackBonus,
                            AttackSpeedBonus = pi.Item.Weapon.AttackSpeedBonus,
                            AttackRange = pi.Item.Weapon.AttackRange,
                            CriticalRateBonus = pi.Item.Weapon.CriticalRateBonus,
                            CriticalDamageBonus = pi.Item.Weapon.CriticalDamageBonus,
                            ManaBonus = pi.Item.Weapon.ManaBonus,
                            ManaRegenBonus = pi.Item.Weapon.ManaRegenBonus,
                            BuyPrice = pi.Item.BuyPrice,
                            SellPrice = pi.Item.SellPrice,
                            PassiveEffect = pi.Item.Weapon.PassiveEffect,
                        };

                return new InventoryItemResponse
                {
                    PlayerItemId = pi.Id,
                    ItemId = pi.ItemId,
                    Name = pi.Item.Name,
                    Category = pi.Item.Category,
                    Description = pi.Item.Description,
                    ImageUrl = pi.Item.ImageUrl,
                    Quantity = pi.Quantity,
                    IsEquipped = isEquipped,
                    BuyPrice = pi.Item.BuyPrice,
                    SellPrice = pi.Item.SellPrice,
                    IsSellable = pi.Item.IsSellable,
                    Weapon = weaponDetail,
                };
            })
            .ToList();

        Guid? equippedWeaponItemId = mappedItems
            .FirstOrDefault(i => i.IsEquipped && i.Category == CategoryWeapon)
            ?.ItemId;
        Guid? equippedArmorItemId = mappedItems
            .FirstOrDefault(i => i.IsEquipped && i.Category == CategoryArmor)
            ?.ItemId;

        return new PlayerInventoryResponse
        {
            PlayerSaveId = character.PlayerSaveId,
            PlayerCharacterId = character.Id,
            EquippedWeaponItemId = equippedWeaponItemId,
            EquippedArmorItemId = equippedArmorItemId,
            Items = mappedItems,
        };
    }
}
