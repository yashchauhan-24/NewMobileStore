using MobileStore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileStore.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order> GetOrderByIdAsync(int id);
        Task<Order> GetOrderWithItemsAsync(int id);
        Task CreateOrderAsync(Order order, List<CartItem> cartItems);
        Task UpdateOrderStatusAsync(int orderId, string status);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
        Task<Order> PlaceOrderAsync(string userId, string shippingAddress, string paymentMethod, List<CartItem> cartItems);
    }
}