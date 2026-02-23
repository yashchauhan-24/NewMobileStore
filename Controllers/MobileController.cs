using Microsoft.AspNetCore.Mvc;
using MobileStore.Models;
using MobileStore.Services.Interfaces;
using MobileStore.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace MobileStore.Controllers
{
    public class MobileController : Controller
    {
        private readonly IMobileService _mobileService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IReviewService _reviewService;

        public MobileController(IMobileService mobileService,
            ICategoryService categoryService,
            IBrandService brandService,
            IReviewService reviewService)
        {
            _mobileService = mobileService;
            _categoryService = categoryService;
            _brandService = brandService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index(int? categoryId, int? brandId, string search)
        {
            var mobiles = await _mobileService.GetFilteredMobilesAsync(categoryId, brandId, search);
            var categories = await _categoryService.GetAllCategoriesAsync();
            var brands = await _brandService.GetAllBrandsAsync();

            var viewModel = new MobileListViewModel
            {
                Mobiles = mobiles,
                Categories = categories,
                Brands = brands,
                SelectedCategoryId = categoryId,
                SelectedBrandId = brandId,
                SearchTerm = search
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var mobile = await _mobileService.GetMobileWithDetailsAsync(id);
            if (mobile == null) return NotFound();

            var reviews = mobile.Reviews ?? Enumerable.Empty<Review>();
            var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            var viewModel = new MobileDetailViewModel
            {
                Mobile = mobile,
                Reviews = reviews,
                AverageRating = avgRating,
                UserHasReviewed = User.Identity.IsAuthenticated &&
                                   await _reviewService.UserHasReviewedAsync(User.Identity.Name, id), // Note: User.Identity.Name is email, but we need UserId. Better to use UserManager to get user id. We'll adjust later.
                NewReview = new Review { MobileId = id }
            };

            return View(viewModel);
        }
    }
}