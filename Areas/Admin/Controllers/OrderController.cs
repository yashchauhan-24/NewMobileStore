using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MobileStore.Services.Interfaces;
using System.Threading.Tasks;

namespace MobileStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetOrderWithItemsAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string orderStatus)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            order.OrderStatus = orderStatus;
            await _orderService.UpdateOrderStatusAsync(id, orderStatus);
            TempData["Success"] = "Order status updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}