using RecreateTheWorld.Api.Features.SaveSlots.DTOs;

namespace RecreateTheWorld.Api.Features.SaveSlots.Services;

public interface ISaveSlotService
{
    Task<SaveSlotResponse?> GetCurrentSaveAsync(Guid userId, CancellationToken cancellationToken);

    Task<SaveSlotResponse> CreateOrUpdateSaveAsync(
        Guid userId,
        CreateSaveSlotRequest request,
        CancellationToken cancellationToken
    );
}
