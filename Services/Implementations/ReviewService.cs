using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using MobileStore.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Review>> GetAllReviewsAsync()
        {
            return await _unitOfWork.Reviews.GetAllAsync();
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            return await _unitOfWork.Reviews.GetByIdAsync(id);
        }

        public async Task CreateReviewAsync(Review review)
        {
            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateReviewAsync(Review review)
        {
            _unitOfWork.Reviews.Update(review);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteReviewAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (review != null)
            {
                _unitOfWork.Reviews.Delete(review);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<IEnumerable<Review>> GetReviewsByMobileIdAsync(int mobileId)
        {
            return await _unitOfWork.Reviews.GetReviewsByMobileIdAsync(mobileId);
        }

        public async Task<bool> UserHasReviewedAsync(string userId, int mobileId)
        {
            return await _unitOfWork.Reviews.UserHasReviewedAsync(userId, mobileId);
        }
    }
}