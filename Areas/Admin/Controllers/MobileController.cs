using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MobileStore.Models;
using MobileStore.Services.Interfaces;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MobileStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MobileController : Controller
    {
        private readonly IMobileService _mobileService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MobileController(IMobileService mobileService,
            ICategoryService categoryService,
            IBrandService brandService,
            IWebHostEnvironment webHostEnvironment)
        {
            _mobileService = mobileService;
            _categoryService = categoryService;
            _brandService = brandService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var mobiles = await _mobileService.GetAllMobilesAsync();
            return View(mobiles);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name");
            ViewBag.Brands = new SelectList(await _brandService.GetAllBrandsAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mobile mobile, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    mobile.ImageUrl = "/uploads/" + uniqueFileName;
                }

                await _mobileService.CreateMobileAsync(mobile);
                TempData["Success"] = "Mobile added successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", mobile.CategoryId);
            ViewBag.Brands = new SelectList(await _brandService.GetAllBrandsAsync(), "Id", "Name", mobile.BrandId);
            return View(mobile);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var mobile = await _mobileService.GetMobileByIdAsync(id);
            if (mobile == null) return NotFound();

            ViewBag.Categories = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", mobile.CategoryId);
            ViewBag.Brands = new SelectList(await _brandService.GetAllBrandsAsync(), "Id", "Name", mobile.BrandId);
            return View(mobile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Mobile mobile, IFormFile imageFile)
        {
            if (id != mobile.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(mobile.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, mobile.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    mobile.ImageUrl = "/uploads/" + uniqueFileName;
                }

                await _mobileService.UpdateMobileAsync(mobile);
                TempData["Success"] = "Mobile updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", mobile.CategoryId);
            ViewBag.Brands = new SelectList(await _brandService.GetAllBrandsAsync(), "Id", "Name", mobile.BrandId);
            return View(mobile);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var mobile = await _mobileService.GetMobileByIdAsync(id);
            if (mobile == null) return NotFound();
            return View(mobile);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mobile = await _mobileService.GetMobileByIdAsync(id);
            if (mobile != null)
            {
                // Delete image
                if (!string.IsNullOrEmpty(mobile.ImageUrl))
                {
                    var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, mobile.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }
                await _mobileService.DeleteMobileAsync(id);
                TempData["Success"] = "Mobile deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}