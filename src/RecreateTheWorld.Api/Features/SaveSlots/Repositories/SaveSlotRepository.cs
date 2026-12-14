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

    public Task<SaveSlot?> GetPrimaryByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbContext
            .SaveSlots.AsNoTracking()
            .Include(slot => slot.Character)
            .Where(slot => slot.UserId == userId)
            .OrderByDescending(slot => slot.UpdatedAt)
            .ThenBy(slot => slot.SlotIndex)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<SaveSlot?> GetByUserAndSlotAsync(
        Guid userId,
        short slotIndex,
        CancellationToken cancellationToken
    )
    {
        return _dbContext
            .SaveSlots.Include(slot => slot.Character)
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

    public void Add(SaveSlot saveSlot) => _dbContext.SaveSlots.Add(saveSlot);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
