using MobileStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Interfaces
{
    public interface IMobileRepository
    {
        Task<IEnumerable<Mobile>> GetAllAsync();
        Task<Mobile> GetByIdAsync(int id);
        Task AddAsync(Mobile mobile);
        void Update(Mobile mobile);
        void Delete(Mobile mobile);
        Task<IEnumerable<Mobile>> GetMobilesWithCategoryAndBrandAsync();
        Task<Mobile> GetMobileWithDetailsAsync(int id);
        Task<IEnumerable<Mobile>> GetFilteredMobilesAsync(int? categoryId, int? brandId, string search);
    }
}