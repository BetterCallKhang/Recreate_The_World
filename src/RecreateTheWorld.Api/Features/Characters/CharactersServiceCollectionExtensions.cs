using RecreateTheWorld.Api.Features.Characters.Repositories;
using RecreateTheWorld.Api.Features.Characters.Services;

namespace RecreateTheWorld.Api.Features.Characters;

public static class CharactersServiceCollectionExtensions
{
    public static IServiceCollection AddCharactersFeature(
        this IServiceCollection services
    )
    {
        services.AddScoped<ICharacterRepository, CharacterRepository>();
        services.AddScoped<ICharacterService, CharacterService>();

        return services;
    }
}
