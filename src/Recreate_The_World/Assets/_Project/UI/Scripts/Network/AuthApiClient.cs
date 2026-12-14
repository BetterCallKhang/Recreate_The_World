using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;

namespace Game.UI.Network
{
    public sealed class AuthApiClient : IAuthApiClient
    {
        private readonly HttpApiClient _httpClient;

        public AuthApiClient(string baseUrl)
        {
            _httpClient = new HttpApiClient(baseUrl);
        }

        public Task<ApiResult<AuthTokenResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            return _httpClient.PostJsonAsync<RegisterRequestDto, AuthTokenResponseDto>(
                "/api/auth/register",
                request
            );
        }

        public Task<ApiResult<AuthTokenResponseDto>> LoginAsync(LoginRequestDto request)
        {
            return _httpClient.PostJsonAsync<LoginRequestDto, AuthTokenResponseDto>(
                "/api/auth/login",
                request
            );
        }
    }
}
