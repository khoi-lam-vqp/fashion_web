using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using System.Threading.Tasks;

namespace FashionApp.Frontend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class DashboardController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        public DashboardController(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _adminRepo.GetDashboardStatsAsync();
            var orders = await _adminRepo.GetAllOrdersAsync();
            
            ViewBag.Stats = stats;
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var success = await _adminRepo.UpdateOrderStatusAsync(id, status);
            return Json(new { success });
        }
    }
}
