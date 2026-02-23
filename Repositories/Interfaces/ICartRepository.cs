using MobileStore.Models;
using System.Threading.Tasks;

namespace MobileStore.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetCartByUserIdAsync(string userId);
        Task<Cart> GetCartWithItemsAsync(string userId);
        Task AddAsync(Cart cart);
        void Update(Cart cart);
        void Delete(Cart cart);
        Task<CartItem> GetCartItemAsync(int cartId, int mobileId);
        void AddCartItem(CartItem item);
        void UpdateCartItem(CartItem item);
        void RemoveCartItem(CartItem item);
        Task SaveAsync();
    }
}