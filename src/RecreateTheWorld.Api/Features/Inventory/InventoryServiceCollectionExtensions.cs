using RecreateTheWorld.Api.Features.Inventory.Repositories;
using RecreateTheWorld.Api.Features.Inventory.Services;

namespace RecreateTheWorld.Api.Features.Inventory;

public static class InventoryServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryFeature(this IServiceCollection services)
    {
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
}
