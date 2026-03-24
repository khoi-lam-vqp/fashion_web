using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.AspNetCore.Authorization;
using FashionApp.Frontend.Repositories;

namespace FashionApp.Frontend.Controllers
{

    public class CartController : Controller
    {
        private readonly Services.ICartService _cartService;

        public CartController(Services.ICartService cartService)
        {
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult Remove(int variantId)
        {
            _cartService.RemoveFromCart(variantId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int variantId, int quantity)
        {
            _cartService.UpdateQuantity(variantId, quantity);
            return RedirectToAction("Index");
        }

        public IActionResult Clear()
        {
            _cartService.ClearCart();
            return RedirectToAction("Index");
        }
    }
    
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly Services.ICartService _cartService;
        private readonly Repositories.IWebRepository _webRepository;
        private readonly Repositories.IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public CheckoutController(Services.ICartService cartService, 
            Repositories.IWebRepository webRepository, 
            Repositories.IAuthRepository authRepository,
            IConfiguration configuration)
        {
            _cartService = cartService;
            _webRepository = webRepository;
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(int? variantId, int? quantity)
        {
            ViewBag.BackendUrl = _configuration["BackendApiUrl"]?.TrimEnd('/');
            
            // Lấy thông tin người dùng để tự động điền form
            var profile = await _authRepository.GetProfileAsync();
            if (profile != null)
            {
                ViewBag.UserEmail = profile.Email;
                ViewBag.UserFullName = profile.FullName;
                ViewBag.UserPhone = profile.Phone;
                ViewBag.UserAddress = profile.Address;
            }

            if (variantId.HasValue && quantity.HasValue)
            {
                var product = await _webRepository.GetProductByVariantIdAsync(variantId.Value);
                if (product == null) return RedirectToAction("Index", "Cart");

                var variant = product.Variants.FirstOrDefault(v => v.Id == variantId.Value);
                if (variant == null) return RedirectToAction("Index", "Cart");

                var primaryImg = product.Images.OrderByDescending(i => i.IsPrimary).FirstOrDefault();
                var imgUrl = primaryImg?.ImageUrl ?? "";

                var items = new List<Models.CartItem>
                {
                    new Models.CartItem
                    {
                        ProductId = product.Id,
                        VariantId = variantId.Value,
                        Name = product.Name,
                        Color = variant.Color,
                        Size = variant.Size,
                        Price = product.BasePrice + variant.PriceModifier,
                        Quantity = quantity.Value,
                        ImageUrl = imgUrl
                    }
                };
                ViewBag.IsBuyNow = true;
                ViewBag.VariantId = variantId;
                ViewBag.Quantity = quantity;
                return View(items);
            }

            var cart = _cartService.GetCart();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            ViewBag.IsBuyNow = false;
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCheckout(string fullName, string phone, string email, string address, string payment_method, int? variantId, int? quantity)
        {
            List<Models.CartItem> items;
            if (variantId.HasValue && quantity.HasValue)
            {
                var product = await _webRepository.GetProductByVariantIdAsync(variantId.Value);
                var variant = product?.Variants.FirstOrDefault(v => v.Id == variantId.Value);
                if (product == null || variant == null) return RedirectToAction("Index", "Cart");
                
                var primaryImg = product.Images.OrderByDescending(i => i.IsPrimary).FirstOrDefault();
                items = new List<Models.CartItem>
                {
                    new Models.CartItem
                    {
                        ProductId = product.Id,
                        VariantId = variantId.Value,
                        Name = product.Name,
                        Color = variant.Color,
                        Size = variant.Size,
                        Price = product.BasePrice + variant.PriceModifier,
                        Quantity = quantity.Value,
                        ImageUrl = primaryImg?.ImageUrl ?? ""
                    }
                };
            }
            else
            {
                items = _cartService.GetCart();
            }

            if (items == null || items.Count == 0) return RedirectToAction("Index", "Cart");

            var checkoutDto = new DTOs.Order.CheckoutDto
            {
                ShippingAddress = address,
                ShippingPhone = phone,
                Email = email,
                PaymentMethod = payment_method,
                Items = items.Select(i => new DTOs.Order.CheckoutItemDto
                {
                    VariantId = i.VariantId,
                    Quantity = i.Quantity
                }).ToList()
            };

            var result = await _webRepository.CheckoutAsync(checkoutDto);
            if (result == null)
            {
                ModelState.AddModelError("", "Đã có lỗi xảy ra khi tạo đơn hàng. Vui lòng kiểm tra lại tồn kho.");
                ViewBag.IsBuyNow = variantId.HasValue;
                ViewBag.VariantId = variantId;
                ViewBag.Quantity = quantity;
                return View("Index", items);
            }

            if (!variantId.HasValue)
            {
                _cartService.ClearCart();
            }

            if (payment_method.Equals("vnpay", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(result.PaymentUrl))
            {
                return Redirect(result.PaymentUrl);
            }

            return RedirectToAction("Success", new { id = result.Order.Id });
        }

        public IActionResult Success(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}
