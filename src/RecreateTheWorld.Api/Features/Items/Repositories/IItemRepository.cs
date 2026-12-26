using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.Items.Repositories;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync(
        string? category,
        string? rarity,
        CancellationToken cancellationToken
    );

    Task<Weapon?> GetWeaponByItemIdAsync(Guid itemId, CancellationToken cancellationToken);
}
