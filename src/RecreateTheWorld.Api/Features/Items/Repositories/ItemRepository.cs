using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Features.Items.Repositories;

public sealed class ItemRepository : IItemRepository
{
    private readonly AppDbContext _dbContext;

    public ItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Item>> GetAllAsync(
        string? category,
        string? rarity,
        CancellationToken cancellationToken
    )
    {
        IQueryable<Item> query = _dbContext.Items.AsNoTracking().Include(i => i.Weapon);

        if (!string.IsNullOrWhiteSpace(category))
        {
            string normalizedCategory = category.Trim().ToUpperInvariant();
            query = query.Where(i => i.Category == normalizedCategory);
        }

        if (!string.IsNullOrWhiteSpace(rarity))
        {
            string normalizedRarity = rarity.Trim().ToUpperInvariant();
            query = query.Where(i => i.Weapon != null && i.Weapon.Rarity == normalizedRarity);
        }

        return query.OrderBy(i => i.Name).ToListAsync(cancellationToken);
    }

    public Task<Weapon?> GetWeaponByItemIdAsync(Guid itemId, CancellationToken cancellationToken) =>
        _dbContext
            .Weapons.AsNoTracking()
            .Include(w => w.Item)
            .FirstOrDefaultAsync(w => w.ItemId == itemId, cancellationToken);
}
