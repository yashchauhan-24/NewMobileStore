using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MobileStore.Models;
using MobileStore.Services.Interfaces;
using MobileStore.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService, IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userManager = userManager;
        }

        private async Task<string> GetCurrentUserId()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Id;
        }

        public async Task<IActionResult> Index()
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            var cart = await _cartService.GetCartAsync(userId);
            var viewModel = new CartViewModel
            {
                Cart = cart,
                TotalPrice = cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice)
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int mobileId, int quantity = 1)
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            await _cartService.AddToCartAsync(userId, mobileId, quantity);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, int quantity)
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            if (quantity > 0)
            {
                await _cartService.UpdateCartItemAsync(userId, cartItemId, quantity);
            }
            else
            {
                await _cartService.RemoveFromCartAsync(userId, cartItemId);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            await _cartService.RemoveFromCartAsync(userId, cartItemId);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Checkout()
        {
            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            var cart = await _cartService.GetCartAsync(userId);
            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index");
            }

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = await GetCurrentUserId();
            if (userId == null) return Challenge();

            var cart = await _cartService.GetCartAsync(userId);
            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index");
            }

            // Place order using the updated IOrderService method
            var order = await _orderService.PlaceOrderAsync(userId, model.ShippingAddress, model.PaymentMethod, cart.CartItems.ToList());

            // Clear cart
            await _cartService.ClearCartAsync(userId);

            TempData["Success"] = "Order placed successfully.";
            return RedirectToAction("Details", "Order", new { id = order.Id });
        }
    }
}