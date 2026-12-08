using RecreateTheWorld.Api.Core.Domain.Entities;
using RecreateTheWorld.Api.Features.Auth.DTOs;

namespace RecreateTheWorld.Api.Features.Auth.Services;

public interface ITokenService
{
    AuthTokenResponse CreateTokens(User user, DateTimeOffset issuedAt);
}
