using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using System.Threading.Tasks;
using System.Linq;

namespace FashionApp.Frontend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        public UsersController(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _adminRepo.GetAllUsersAsync();
            // Filter only customers for this view as requested "hiển thị danh sách khách hàng"
            var customers = users.Where(u => u.Role == "customer").ToList();
            return View(customers);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var orders = await _adminRepo.GetUserOrdersAsync(id);
            ViewBag.Orders = orders;
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var model = new FashionApp.Frontend.DTOs.Admin.UpdateUserDto
            {
                FullName = user.FullName,
                Phone = user.Phone,
                Address = user.Address
            };

            ViewBag.UserId = id;
            ViewBag.UserEmail = user.Email;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FashionApp.Frontend.DTOs.Admin.UpdateUserDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UserId = id;
                return View(model);
            }

            var success = await _adminRepo.UpdateUserAsync(id, model);
            if (success)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Cập nhật tài khoản thất bại.");
            ViewBag.UserId = id;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _adminRepo.DeleteUserAsync(id);
            return Json(new { success });
        }
    }
}
