using RecreateTheWorld.Api.Features.SaveSlots.Repositories;
using RecreateTheWorld.Api.Features.SaveSlots.Services;

namespace RecreateTheWorld.Api.Features.SaveSlots;

public static class SaveSlotsServiceCollectionExtensions
{
    public static IServiceCollection AddSaveSlotsFeature(this IServiceCollection services)
    {
        services.AddScoped<ISaveSlotRepository, SaveSlotRepository>();
        services.AddScoped<ISaveSlotService, SaveSlotService>();
        return services;
    }
}
