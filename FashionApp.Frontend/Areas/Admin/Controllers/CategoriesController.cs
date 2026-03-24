using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using FashionApp.Frontend.DTOs.Admin;
using System.Threading.Tasks;
using System.Linq;

namespace FashionApp.Frontend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class CategoriesController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        public CategoriesController(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        private List<CategoryDto> FlattenCategories(List<CategoryDto> nodes, int level = 0)
        {
            var result = new List<CategoryDto>();
            if (nodes == null) return result;
            
            foreach (var node in nodes)
            {
                var copy = new CategoryDto
                {
                    Id = node.Id,
                    ParentId = node.ParentId,
                    Slug = node.Slug,
                    Level = level,
                    Name = level == 0 ? node.Name : new string('-', level * 2) + " " + node.Name,
                    SubCategories = node.SubCategories // Keep for reference
                };
                result.Add(copy);
                if (node.SubCategories != null && node.SubCategories.Any())
                {
                    result.AddRange(FlattenCategories(node.SubCategories, level + 1));
                }
            }
            return result;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _adminRepo.GetAllCategoriesAsync();
            var flattened = FlattenCategories(categories);
            return View(flattened);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _adminRepo.GetAllCategoriesAsync();
            // Only allow Root categories as parents to enforce Max Depth 2
            ViewBag.Categories = categories.Where(c => c.ParentId == null).ToList();
            return View(new CreateCategoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryDto model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _adminRepo.GetAllCategoriesAsync();
                ViewBag.Categories = categories.Where(c => c.ParentId == null).ToList();
                return View(model);
            }

            var created = await _adminRepo.CreateCategoryAsync(model);
            if (created != null)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Thêm danh mục thất bại. Vui lòng thử lại.");
            var cats = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = cats.Where(c => c.ParentId == null).ToList();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categories = await _adminRepo.GetAllCategoriesAsync();
            var flattened = FlattenCategories(categories);
            var category = flattened.FirstOrDefault(c => c.Id == id);
            
            if (category == null) return NotFound();

            var model = new UpdateCategoryDto
            {
                Name = category.Name.Replace("-", "").Trim(), // Remove indentation
                Slug = category.Slug,
                ParentId = category.ParentId
            };
            
            // Allow Level 0 parents, excluding itself
            ViewBag.Categories = flattened.Where(c => c.Level == 0 && c.Id != id).ToList(); 
            ViewBag.CategoryId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCategoryDto model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _adminRepo.GetAllCategoriesAsync();
                ViewBag.Categories = FlattenCategories(categories).Where(c => c.Level == 0 && c.Id != id).ToList();
                ViewBag.CategoryId = id;
                return View(model);
            }

            var success = await _adminRepo.UpdateCategoryAsync(id, model);
            if (success)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Cập nhật danh mục thất bại.");
            var cats = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = FlattenCategories(cats).Where(c => c.Level == 0 && c.Id != id).ToList();
            ViewBag.CategoryId = id;
            return View(model);
        }
        
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _adminRepo.DeleteCategoryAsync(id);
            return Json(new { success });
        }
    }
}
