using MobileStore.Models;
using System.Threading.Tasks;

namespace MobileStore.Services.Interfaces
{
    public interface ICartService
    {
        Task<Cart> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, int mobileId, int quantity);
        Task UpdateCartItemAsync(string userId, int cartItemId, int quantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
        Task<int> GetCartCountAsync(string userId);
    }
}