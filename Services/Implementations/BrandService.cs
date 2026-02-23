using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using MobileStore.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Brand>> GetAllBrandsAsync()
        {
            return await _unitOfWork.Brands.GetAllAsync();
        }

        public async Task<Brand> GetBrandByIdAsync(int id)
        {
            return await _unitOfWork.Brands.GetByIdAsync(id);
        }

        public async Task CreateBrandAsync(Brand brand)
        {
            await _unitOfWork.Brands.AddAsync(brand);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateBrandAsync(Brand brand)
        {
            _unitOfWork.Brands.Update(brand);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteBrandAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);
            if (brand != null)
            {
                _unitOfWork.Brands.Delete(brand);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<bool> BrandExistsAsync(int id)
        {
            return await _unitOfWork.Brands.ExistsAsync(id);
        }
    }
}