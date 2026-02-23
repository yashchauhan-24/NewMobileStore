using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MobileStore.Models;
using MobileStore.Services.Interfaces;
using System.Threading.Tasks;

namespace MobileStore.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Details", "Mobile", new { id = review.MobileId });
            }

            var user = await _userManager.GetUserAsync(User);
            review.UserId = user.Id;
            review.CreatedAt = System.DateTime.Now;

            if (await _reviewService.UserHasReviewedAsync(user.Id, review.MobileId))
            {
                // User already reviewed
                TempData["Error"] = "You have already reviewed this product.";
            }
            else
            {
                await _reviewService.CreateReviewAsync(review);
                TempData["Success"] = "Review submitted successfully.";
            }

            return RedirectToAction("Details", "Mobile", new { id = review.MobileId });
        }
    }
}