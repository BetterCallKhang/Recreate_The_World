using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.Characters.Repositories;

public interface ICharacterRepository
{
    Task<List<Character>> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    );

    Task<int> CountAsync(
        CancellationToken cancellationToken
    );
}
