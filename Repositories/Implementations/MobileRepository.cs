using Microsoft.EntityFrameworkCore;
using MobileStore.Data;
using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Implementations
{
    public class MobileRepository : IMobileRepository
    {
        private readonly ApplicationDbContext _context;

        public MobileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Mobile>> GetAllAsync()
        {
            return await _context.Mobiles.ToListAsync();
        }

        public async Task<Mobile> GetByIdAsync(int id)
        {
            return await _context.Mobiles.FindAsync(id);
        }

        public async Task AddAsync(Mobile mobile)
        {
            await _context.Mobiles.AddAsync(mobile);
        }

        public void Update(Mobile mobile)
        {
            _context.Mobiles.Update(mobile);
        }

        public void Delete(Mobile mobile)
        {
            _context.Mobiles.Remove(mobile);
        }

        public async Task<IEnumerable<Mobile>> GetMobilesWithCategoryAndBrandAsync()
        {
            return await _context.Mobiles
                .Include(m => m.Category)
                .Include(m => m.Brand)
                .ToListAsync();
        }

        public async Task<Mobile> GetMobileWithDetailsAsync(int id)
        {
            return await _context.Mobiles
                .Include(m => m.Category)
                .Include(m => m.Brand)
                .Include(m => m.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Mobile>> GetFilteredMobilesAsync(int? categoryId, int? brandId, string search)
        {
            var query = _context.Mobiles
                .Include(m => m.Category)
                .Include(m => m.Brand)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(m => m.CategoryId == categoryId);

            if (brandId.HasValue)
                query = query.Where(m => m.BrandId == brandId);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Name.Contains(search) || m.Description.Contains(search));

            return await query.ToListAsync();
        }
    }
}