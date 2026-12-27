using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.SaveSlots.Repositories;

public interface ISaveSlotRepository
{
    Task<SaveSlot1?> GetPrimaryByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<List<SaveSlot1>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<SaveSlot1?> GetByIdAndUserAsync(
        Guid slotId,
        Guid userId,
        CancellationToken cancellationToken
    );

    Task<SaveSlot1?> GetByUserAndSlotAsync(
        Guid userId,
        short slotIndex,
        CancellationToken cancellationToken
    );

    Task<Character?> GetCharacterByClassNameAsync(
        string normalizedClassName,
        CancellationToken cancellationToken
    );

    void Add(SaveSlot1 saveSlot);

    void Remove(SaveSlot1 saveSlot);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
