using RecreateTheWorld.Api.Features.SaveSlots.DTOs;

namespace RecreateTheWorld.Api.Features.SaveSlots.Services;

public interface ISaveSlotService
{
    Task<SaveSlotResponse?> GetCurrentSaveAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SaveSlotResponse>> GetAllSavesAsync(
        Guid userId,
        CancellationToken cancellationToken
    );

    Task<SaveSlotResponse> CreateOrUpdateSaveAsync(
        Guid userId,
        CreateSaveSlotRequest request,
        CancellationToken cancellationToken
    );

    Task<bool> DeleteSaveAsync(Guid userId, Guid slotId, CancellationToken cancellationToken);
}
