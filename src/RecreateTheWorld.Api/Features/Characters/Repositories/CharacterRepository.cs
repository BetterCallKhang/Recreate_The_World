using Microsoft.EntityFrameworkCore;
using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Core.Persistence;

namespace RecreateTheWorld.Api.Features.Characters.Repositories;

public sealed class CharacterRepository : ICharacterRepository
{
    private readonly AppDbContext _dbContext;

    public CharacterRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Character>> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        return _dbContext.Characters
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.ClassName)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(
        CancellationToken cancellationToken
    )
    {
        return _dbContext.Characters
            .Where(c => c.IsActive)
            .CountAsync(cancellationToken);
    }
}
