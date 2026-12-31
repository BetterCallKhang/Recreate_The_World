using RecreateTheWorld.Api.Features.Characters.DTOs;

namespace RecreateTheWorld.Api.Features.Characters.Services;

public interface ICharacterService
{
    Task<CharacterListResponse> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    );
}
