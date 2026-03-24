using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using System.Threading.Tasks;

namespace FashionApp.Frontend.Controllers
{
    [Authorize] // Yêu cầu phải đăng nhập
    public class ProfileController : Controller
    {
        private readonly IAuthRepository _authRepo;
        private readonly IWebRepository _webRepo;

        public ProfileController(IAuthRepository authRepo, IWebRepository webRepo)
        {
            _authRepo = authRepo;
            _webRepo = webRepo;
        }

        [HttpGet]
        public IActionResult Orders()
        {
            return RedirectToAction("Index", new { tab = "orders" });
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _webRepo.GetOrderDetailAsync(id);
            if (order == null) return NotFound();
            
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var success = await _webRepo.CancelOrderAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Hủy đơn hàng thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng này. Có thể đơn hàng đã được xử lý hoặc có lỗi xảy ra.";
            }
            
            return RedirectToAction("OrderDetail", new { id = id });
        }

        [HttpGet]
        public async Task<IActionResult> Index(string tab = "profile")
        {
            ViewBag.ActiveTab = tab;
            var profile = await _authRepo.GetProfileAsync();
            if (profile == null) return RedirectToAction("Login", "Auth");
            
            var orders = await _webRepo.GetMyOrdersAsync();
            
            var viewModel = new FashionApp.Frontend.ViewModels.Auth.ProfileViewModel
            {
                Email = profile.Email,
                FullName = profile.FullName,
                Phone = profile.Phone,
                Address = profile.Address,
                Orders = orders ?? new List<FashionApp.Frontend.DTOs.Admin.OrderDto>()
            };
            
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FashionApp.Frontend.ViewModels.Auth.ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Orders = await _webRepo.GetMyOrdersAsync();
                return View(model);
            }

            var success = await _authRepo.UpdateProfileAsync(model);
            if (success)
            {
                ViewBag.SuccessMessage = "Cập nhật thông tin thành công!";
            }
            else
            {
                ModelState.AddModelError("", "Cập nhật thông tin thất bại. Vui lòng thử lại.");
            }

            // Refresh data
            var currentProfile = await _authRepo.GetProfileAsync();
            if (currentProfile != null) model.Email = currentProfile.Email;
            model.Orders = await _webRepo.GetMyOrdersAsync();

            return View(model);
        }
    }
}
