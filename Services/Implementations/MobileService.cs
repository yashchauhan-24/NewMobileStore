using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using MobileStore.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Services.Implementations
{
    public class MobileService : IMobileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MobileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Mobile>> GetAllMobilesAsync()
        {
            return await _unitOfWork.Mobiles.GetMobilesWithCategoryAndBrandAsync();
        }

        public async Task<Mobile> GetMobileByIdAsync(int id)
        {
            return await _unitOfWork.Mobiles.GetByIdAsync(id);
        }

        public async Task<Mobile> GetMobileWithDetailsAsync(int id)
        {
            return await _unitOfWork.Mobiles.GetMobileWithDetailsAsync(id);
        }

        public async Task CreateMobileAsync(Mobile mobile)
        {
            await _unitOfWork.Mobiles.AddAsync(mobile);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateMobileAsync(Mobile mobile)
        {
            _unitOfWork.Mobiles.Update(mobile);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteMobileAsync(int id)
        {
            var mobile = await _unitOfWork.Mobiles.GetByIdAsync(id);
            if (mobile != null)
            {
                _unitOfWork.Mobiles.Delete(mobile);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<IEnumerable<Mobile>> GetFilteredMobilesAsync(int? categoryId, int? brandId, string search)
        {
            return await _unitOfWork.Mobiles.GetFilteredMobilesAsync(categoryId, brandId, search);
        }
    }
}