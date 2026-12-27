using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Features.SaveSlots.Repositories;

public sealed class SaveSlotRepository : ISaveSlotRepository
{
    private readonly AppDbContext _dbContext;

    public SaveSlotRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<SaveSlot1?> GetPrimaryByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return BuildSlotWithCharacterQuery(asNoTracking: true)
            .Where(slot => slot.UserId == userId)
            .OrderByDescending(slot => slot.UpdatedAt)
            .ThenBy(slot => slot.SlotIndex)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<SaveSlot1>> GetAllByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        return BuildSlotWithCharacterQuery(asNoTracking: true)
            .Where(slot => slot.UserId == userId)
            .OrderBy(slot => slot.SlotIndex)
            .ToListAsync(cancellationToken);
    }

    public Task<SaveSlot1?> GetByIdAndUserAsync(
        Guid slotId,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        return BuildSlotWithCharacterQuery(asNoTracking: false)
            .FirstOrDefaultAsync(
                slot => slot.Id == slotId && slot.UserId == userId,
                cancellationToken
            );
    }

    public Task<SaveSlot1?> GetByUserAndSlotAsync(
        Guid userId,
        short slotIndex,
        CancellationToken cancellationToken
    )
    {
        return BuildSlotWithCharacterQuery(asNoTracking: false)
            .FirstOrDefaultAsync(
                slot => slot.UserId == userId && slot.SlotIndex == slotIndex,
                cancellationToken
            );
    }

    public Task<Character?> GetCharacterByClassNameAsync(
        string normalizedClassName,
        CancellationToken cancellationToken
    )
    {
        return _dbContext
            .Characters.AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.ClassName.ToLower() == normalizedClassName,
                cancellationToken
            );
    }

    public void Add(SaveSlot1 saveSlot) => _dbContext.SaveSlots1.Add(saveSlot);

    public void Remove(SaveSlot1 saveSlot) => _dbContext.SaveSlots1.Remove(saveSlot);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _dbContext.SaveChangesAsync(cancellationToken);

    private IQueryable<SaveSlot1> BuildSlotWithCharacterQuery(bool asNoTracking)
    {
        IQueryable<SaveSlot1> query = _dbContext
            .SaveSlots1.Include(slot => slot.PlayerSaves)
                .ThenInclude(ps => ps.PlayerCharacter)
                    .ThenInclude(pc => pc!.Character);

        return asNoTracking ? query.AsNoTracking() : query;
    }
}
