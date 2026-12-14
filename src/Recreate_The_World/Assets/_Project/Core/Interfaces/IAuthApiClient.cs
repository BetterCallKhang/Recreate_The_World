using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;

namespace Game.Core.Interfaces
{
    public interface IAuthApiClient
    {
        Task<ApiResult<AuthTokenResponseDto>> RegisterAsync(RegisterRequestDto request);
    }
}
