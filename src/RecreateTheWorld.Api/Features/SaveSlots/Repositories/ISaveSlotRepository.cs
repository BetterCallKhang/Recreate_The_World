using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.SaveSlots.Repositories;

public interface ISaveSlotRepository
{
    Task<SaveSlot?> GetPrimaryByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<SaveSlot?> GetByUserAndSlotAsync(
        Guid userId,
        short slotIndex,
        CancellationToken cancellationToken
    );

    Task<Character?> GetCharacterByClassNameAsync(
        string normalizedClassName,
        CancellationToken cancellationToken
    );

    void Add(SaveSlot saveSlot);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
