using MobileStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Interfaces
{
    public interface IBrandRepository
    {
        Task<IEnumerable<Brand>> GetAllAsync();
        Task<Brand> GetByIdAsync(int id);
        Task AddAsync(Brand brand);
        void Update(Brand brand);
        void Delete(Brand brand);
        Task<bool> ExistsAsync(int id);
    }
}