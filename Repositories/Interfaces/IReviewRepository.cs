using MobileStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review> GetByIdAsync(int id);
        Task AddAsync(Review review);
        void Update(Review review);
        void Delete(Review review);
        Task<IEnumerable<Review>> GetReviewsByMobileIdAsync(int mobileId);
        Task<bool> UserHasReviewedAsync(string userId, int mobileId);
    }
}