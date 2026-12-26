using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.Inventory.Repositories;

public interface IInventoryRepository
{
    Task<PlayerCharacter?> GetCharacterBySaveAndUserAsync(
        Guid playerSaveId,
        Guid userId,
        bool asNoTracking,
        CancellationToken cancellationToken
    );

    Task<Dictionary<Guid, Item>> GetItemsByIdsAsync(
        IReadOnlyCollection<Guid> itemIds,
        CancellationToken cancellationToken
    );

    void AddPlayerItem(PlayerItem playerItem);

    void RemovePlayerItem(PlayerItem playerItem);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
