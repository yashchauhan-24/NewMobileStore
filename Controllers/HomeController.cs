using Microsoft.AspNetCore.Mvc;
using MobileStore.Services.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMobileService _mobileService;

        public HomeController(IMobileService mobileService)
        {
            _mobileService = mobileService;
        }

        public async Task<IActionResult> Index()
        {
            var mobiles = await _mobileService.GetAllMobilesAsync();
            var featured = mobiles.Take(8); // just first 8 as featured
            return View(featured);
        }
    }
}