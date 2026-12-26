using RecreateTheWorld.Api.Features.Items.DTOs;

namespace RecreateTheWorld.Api.Features.Items.Services;

public interface IItemService
{
    Task<IReadOnlyList<ItemSummaryResponse>> GetAllAsync(
        string? category,
        string? rarity,
        CancellationToken cancellationToken
    );

    Task<WeaponDetailResponse?> GetWeaponByItemIdAsync(
        Guid itemId,
        CancellationToken cancellationToken
    );
}
