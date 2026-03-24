using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using FashionApp.Frontend.ViewModels.Admin;
using FashionApp.Frontend.DTOs.Admin;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace FashionApp.Frontend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class ProductsController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        public ProductsController(IAdminRepository adminRepo)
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
                    Name = level == 0 ? node.Name : new string('-', level * 2) + " " + node.Name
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
            var products = await _adminRepo.GetAllProductsAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = FlattenCategories(categories);
            return View(new CreateProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _adminRepo.GetAllCategoriesAsync();
                ViewBag.Categories = FlattenCategories(categories);
                return View(model);
            }

            if (model.ImageFiles == null || !model.ImageFiles.Any())
            {
                ModelState.AddModelError("ImageFiles", "Vui lòng chọn ít nhất một ảnh đại diện cho sản phẩm mới.");
                var categories = await _adminRepo.GetAllCategoriesAsync();
                ViewBag.Categories = FlattenCategories(categories);
                return View(model);
            }

            var dto = new CreateProductDto
            {
                Name = model.Name,
                CategoryId = model.CategoryId,
                Description = model.Description,
                BasePrice = model.BasePrice,
                Variants = model.Variants?.Select(v => new ProductVariantDto
                {
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    PriceModifier = v.PriceModifier
                }).ToList() ?? new List<ProductVariantDto>()
            };

            var createdProduct = await _adminRepo.CreateProductAsync(dto);
            if (createdProduct != null && createdProduct.Id > 0)
            {
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    bool isFirst = true;
                    foreach (var file in model.ImageFiles)
                    {
                        await _adminRepo.UploadProductImageAsync(createdProduct.Id, file, isFirst);
                        isFirst = false;
                    }
                }
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Thêm sản phẩm thất bại. API từ chối hoặc Token hết hạn.");
            var cats = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = FlattenCategories(cats);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var products = await _adminRepo.GetAllProductsAsync();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var categories = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = FlattenCategories(categories);

            var model = new CreateProductViewModel
            {
                Name = product.Name,
                CategoryId = product.CategoryId,
                Description = product.Description,
                BasePrice = product.BasePrice,
                Variants = product.Variants?.Select(v => new ProductVariantViewModel
                {
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    PriceModifier = v.PriceModifier
                }).ToList() ?? new List<ProductVariantViewModel>()
            };
            ViewBag.ProductId = id;
            ViewBag.ImageUrl = product.Images?.FirstOrDefault()?.ImageUrl;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _adminRepo.GetAllCategoriesAsync();
                ViewBag.Categories = FlattenCategories(categories);
                ViewBag.ProductId = id;
                return View(model);
            }

            var dto = new CreateProductDto
            {
                Name = model.Name,
                CategoryId = model.CategoryId,
                Description = model.Description,
                BasePrice = model.BasePrice,
                Variants = model.Variants?.Select(v => new ProductVariantDto
                {
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    PriceModifier = v.PriceModifier
                }).ToList() ?? new List<ProductVariantDto>()
            };

            var success = await _adminRepo.UpdateProductAsync(id, dto);
            if (success)
            {
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    bool isFirst = true;
                    foreach (var file in model.ImageFiles)
                    {
                        await _adminRepo.UploadProductImageAsync(id, file, isFirst);
                        isFirst = false;
                    }
                }
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Cập nhật sản phẩm thất bại.");
            var cats = await _adminRepo.GetAllCategoriesAsync();
            ViewBag.Categories = FlattenCategories(cats);
            ViewBag.ProductId = id;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _adminRepo.DeleteProductAsync(id);
            return Json(new { success });
        }
    }
}
