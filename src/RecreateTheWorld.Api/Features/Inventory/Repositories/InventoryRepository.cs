using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Features.Inventory.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _dbContext;

    public InventoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PlayerCharacter?> GetCharacterBySaveAndUserAsync(
        Guid playerSaveId,
        Guid userId,
        bool asNoTracking,
        CancellationToken cancellationToken
    )
    {
        IQueryable<PlayerCharacter> query = _dbContext
            .PlayerCharacters.Include(pc => pc.PlayerSave)
            .Include(pc => pc.PlayerItems)
                .ThenInclude(pi => pi.Item)
                    .ThenInclude(i => i.Weapon)
            .Include(pc => pc.PlayerItems)
                .ThenInclude(pi => pi.PlayerWeapon)
            .Include(pc => pc.PlayerItems)
                .ThenInclude(pi => pi.PlayerArmor)
            .Include(pc => pc.PlayerItems)
                .ThenInclude(pi => pi.PlayerConsumable);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(
            pc => pc.PlayerSaveId == playerSaveId && pc.PlayerSave.UserId == userId,
            cancellationToken
        );
    }

    public async Task<Dictionary<Guid, Item>> GetItemsByIdsAsync(
        IReadOnlyCollection<Guid> itemIds,
        CancellationToken cancellationToken
    )
    {
        if (itemIds.Count == 0)
        {
            return new Dictionary<Guid, Item>();
        }

        List<Item> items = await _dbContext
            .Items.AsNoTracking()
            .Include(i => i.Weapon)
            .Where(i => itemIds.Contains(i.Id))
            .ToListAsync(cancellationToken);

        return items.ToDictionary(i => i.Id);
    }

    public void AddPlayerItem(PlayerItem playerItem) => _dbContext.PlayerItems.Add(playerItem);

    public void RemovePlayerItem(PlayerItem playerItem) =>
        _dbContext.PlayerItems.Remove(playerItem);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
