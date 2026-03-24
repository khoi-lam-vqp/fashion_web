using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using System.Threading.Tasks;

namespace FashionApp.Frontend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "admin")]
    public class OrdersController : Controller
    {
        private readonly IAdminRepository _adminRepo;

        public OrdersController(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _adminRepo.GetAllOrdersAsync();
            return View(orders);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var order = await _adminRepo.GetOrderByIdAsync(id);
            if (order == null || order.Id == 0) return NotFound();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var success = await _adminRepo.UpdateOrderStatusAsync(id, status);
            return Json(new { success });
        }
    }
}
