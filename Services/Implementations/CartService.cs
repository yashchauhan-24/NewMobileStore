using Microsoft.EntityFrameworkCore;
using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using MobileStore.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.CompleteAsync();
                cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            }
            return cart;
        }

        public async Task AddToCartAsync(string userId, int mobileId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var mobile = await _unitOfWork.Mobiles.GetByIdAsync(mobileId);
            if (mobile == null) return;

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.MobileId == mobileId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                _unitOfWork.Carts.UpdateCartItem(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    MobileId = mobileId,
                    Quantity = quantity,
                    UnitPrice = mobile.Price
                };
                _unitOfWork.Carts.AddCartItem(cartItem);
            }
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateCartItemAsync(string userId, int cartItemId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                item.Quantity = quantity;
                _unitOfWork.Carts.UpdateCartItem(item);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                _unitOfWork.Carts.RemoveCartItem(item);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            if (cart != null)
            {
                foreach (var item in cart.CartItems.ToList())
                {
                    _unitOfWork.Carts.RemoveCartItem(item);
                }
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<int> GetCartCountAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            return cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
        }
    }
}