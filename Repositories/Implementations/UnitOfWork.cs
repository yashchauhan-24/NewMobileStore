using MobileStore.Data;
using MobileStore.Repositories.Interfaces;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context,
            ICategoryRepository categories,
            IBrandRepository brands,
            IMobileRepository mobiles,
            ICartRepository carts,
            IOrderRepository orders,
            IReviewRepository reviews)
        {
            _context = context;
            Categories = categories;
            Brands = brands;
            Mobiles = mobiles;
            Carts = carts;
            Orders = orders;
            Reviews = reviews;
        }

        public ICategoryRepository Categories { get; }
        public IBrandRepository Brands { get; }
        public IMobileRepository Mobiles { get; }
        public ICartRepository Carts { get; }
        public IOrderRepository Orders { get; }
        public IReviewRepository Reviews { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}