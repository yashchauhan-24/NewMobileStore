using MobileStore.Models;
using MobileStore.Repositories.Interfaces;
using MobileStore.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _unitOfWork.Orders.GetAllAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            return await _unitOfWork.Orders.GetByIdAsync(id);
        }

        public async Task<Order> GetOrderWithItemsAsync(int id)
        {
            return await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
        }

        public async Task CreateOrderAsync(Order order, List<CartItem> cartItems)
        {
            order.OrderItems = cartItems.Select(ci => new OrderItem
            {
                MobileId = ci.MobileId,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice
            }).ToList();

            order.TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                _unitOfWork.Orders.Update(order);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId)
        {
            return await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        }

        public async Task<Order> PlaceOrderAsync(string userId, string shippingAddress, string paymentMethod, List<CartItem> cartItems)
        {
            var order = new Order
            {
                UserId = userId,
                ShippingAddress = shippingAddress,
                PaymentMethod = paymentMethod,
                OrderStatus = "Pending",
                OrderDate = DateTime.Now
            };

            order.OrderItems = cartItems.Select(ci => new OrderItem
            {
                MobileId = ci.MobileId,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice
            }).ToList();

            order.TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);

            await _unitOfWork.Orders.AddAsync(order);
            // Optionally reduce stock
            foreach (var item in order.OrderItems)
            {
                var mobile = await _unitOfWork.Mobiles.GetByIdAsync(item.MobileId);
                if (mobile != null)
                {
                    mobile.StockQuantity -= item.Quantity;
                    _unitOfWork.Mobiles.Update(mobile);
                }
            }
            await _unitOfWork.CompleteAsync();
            return order;
        }
    }
}