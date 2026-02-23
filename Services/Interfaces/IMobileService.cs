using MobileStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Services.Interfaces
{
    public interface IMobileService
    {
        Task<IEnumerable<Mobile>> GetAllMobilesAsync();
        Task<Mobile> GetMobileByIdAsync(int id);
        Task<Mobile> GetMobileWithDetailsAsync(int id);
        Task CreateMobileAsync(Mobile mobile);
        Task UpdateMobileAsync(Mobile mobile);
        Task DeleteMobileAsync(int id);
        Task<IEnumerable<Mobile>> GetFilteredMobilesAsync(int? categoryId, int? brandId, string search);
    }
}