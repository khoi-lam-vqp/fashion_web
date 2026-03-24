using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using FashionApp.Frontend.Services;
using Microsoft.Extensions.Configuration;

namespace FashionApp.Frontend.Controllers
{
    [Route("Product")]
    public class ProductController : Controller
    {
        private readonly IWebRepository _webRepository;
        private readonly ICartService _cartService;
        private readonly string _backendUrl;

        public ProductController(IWebRepository webRepository, ICartService cartService, IConfiguration configuration)
        {
            _webRepository = webRepository;
            _cartService = cartService;
            _backendUrl = configuration["BackendApiUrl"]?.TrimEnd('/') ?? "http://localhost:5117"; // Adjusted default port to match original
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(string? category)
        {
            var products = await _webRepository.GetProductsByCategoryAsync(category);
            
            if (string.IsNullOrEmpty(category))
            {
                var categories = await _webRepository.GetCategoriesAsync();
                ViewBag.Categories = categories;
            }

            ViewBag.Category = category;
            ViewBag.BackendUrl = _backendUrl;
            return View(products);
        }

        [HttpGet("Search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return RedirectToAction("Index");
            }

            var products = await _webRepository.SearchProductsAsync(q);
            ViewBag.Query = q;
            ViewBag.BackendUrl = _backendUrl;
            return View(products);
        }

        [Route("Detail/{id}")]
        public async Task<IActionResult> Detail(int id)
        {
            var product = await _webRepository.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.BackendUrl = _backendUrl;
            return View(product);
        }

        [HttpPost("Buy")]
        public IActionResult Buy(int productId, int variantId, int quantity)
        {
            return RedirectToAction("Index", "Checkout", new { variantId = variantId, quantity = quantity });
        }

        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart(int productId, int variantId, int quantity)
        {
            await AddToCartInternal(productId, variantId, quantity);
            TempData["SuccessMessage"] = "Đã thêm sản phẩm vào giỏ hàng!";
            return RedirectToAction("Detail", new { id = productId });
        }

        private async Task AddToCartInternal(int productId, int variantId, int quantity)
        {
            var product = await _webRepository.GetProductByIdAsync(productId);
            if (product == null) return;

            var variant = product.Variants.FirstOrDefault(v => v.Id == variantId);
            if (variant == null) return;

            var primaryImg = product.Images.FirstOrDefault(i => i.IsPrimary) ?? product.Images.FirstOrDefault();
            var imgUrl = primaryImg?.ImageUrl ?? "";

            var cartItem = new Models.CartItem
            {
                ProductId = productId,
                VariantId = variantId,
                Name = product.Name,
                Color = variant.Color,
                Size = variant.Size,
                Price = product.BasePrice + variant.PriceModifier,
                Quantity = quantity,
                ImageUrl = imgUrl
            };

            _cartService.AddToCart(cartItem);
        }
    }
}
