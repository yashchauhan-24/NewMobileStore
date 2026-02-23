using System;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        IBrandRepository Brands { get; }
        IMobileRepository Mobiles { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        IReviewRepository Reviews { get; }
        Task<int> CompleteAsync();
    }
}