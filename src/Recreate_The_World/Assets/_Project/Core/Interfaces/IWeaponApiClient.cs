using System.Threading.Tasks;
using Game.Core.Common.Entities;
using Game.Core.Common.Responses;

namespace Game.Core.Interfaces
{
    // Interface truy vấn dữ liệu vũ khí từ Backend API để gameplay không phụ thuộc UnityWebRequest.
    public interface IWeaponApiClient
    {
        Task<ApiResult<WeaponRecord>> GetWeaponByItemIdAsync(string itemId);
    }
}
