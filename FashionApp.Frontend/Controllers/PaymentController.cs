using Microsoft.AspNetCore.Mvc;
using FashionApp.Frontend.Repositories;
using System.Threading.Tasks;
using System;

namespace FashionApp.Frontend.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IWebRepository _webRepository;

        public PaymentController(IWebRepository webRepository)
        {
            _webRepository = webRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create(double amount)
        {
            var model = new VNPayRequestModel
            {
                Amount = amount,
                CreatedDate = DateTime.Now,
                Description = "Thanh toan don hang",
                FullName = "Khach hang",
                OrderId = new Random().Next(1000, 9999) // Placeholder for real OrderId
            };

            var url = await _webRepository.CreatePaymentAsync(model);
            if (string.IsNullOrEmpty(url))
            {
                return RedirectToAction("Index", "Cart");
            }

            return Redirect(url);
        }

        [HttpGet]
        public async Task<IActionResult> Callback()
        {
            var queryString = Request.QueryString.ToString();
            var result = await _webRepository.GetPaymentResultAsync(queryString);
            
            return View("Result", result);
        }
    }
}
