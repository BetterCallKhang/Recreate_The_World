using RecreateTheWorld.Api.Core.Domain.Entities;

namespace RecreateTheWorld.Api.Features.Auth.Repositories;

public interface IAuthRepository
{
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);

    void Add(User user);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
