using RecreateTheWorld.Api.Features.Items.Repositories;
using RecreateTheWorld.Api.Features.Items.Services;

namespace RecreateTheWorld.Api.Features.Items;

public static class ItemsServiceCollectionExtensions
{
    public static IServiceCollection AddItemsFeature(this IServiceCollection services)
    {
        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IItemService, ItemService>();
        return services;
    }
}
