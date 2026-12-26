using RecreateTheWorld.Api.Features.Inventory.DTOs;

namespace RecreateTheWorld.Api.Features.Inventory.Services;

public interface IInventoryService
{
    Task<PlayerInventoryResponse?> GetInventoryAsync(
        Guid userId,
        Guid playerSaveId,
        CancellationToken cancellationToken
    );

    Task<PlayerInventoryResponse?> SyncInventoryAsync(
        Guid userId,
        Guid playerSaveId,
        SyncInventoryRequest request,
        CancellationToken cancellationToken
    );
}
