using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FashionApp.DTOs.Order;
using FashionApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All order actions require login
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto request, [FromServices] IVNPayService vnPayService, [FromServices] FashionApp.Data.AppDbContext context)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized();

                var result = await _orderService.CreateOrderAsync(userId, request);
                
                string? paymentUrl = null;
                if (request.PaymentMethod.Equals("vnpay", StringComparison.OrdinalIgnoreCase))
                {
                    var order = await context.Orders.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == result.Id);
                    paymentUrl = order != null ? vnPayService.CreatePaymentUrl(HttpContext, new VNPayRequestModel {
                        OrderId = order.Id,
                        Amount = (double)order.TotalPrice,
                        FullName = order.User?.FullName ?? "Khach hang",
                        Description = "Thanh toan don hang #" + order.Id,
                        CreatedDate = DateTime.Now
                    }) : null;
                }

                return Ok(new { 
                    Order = result, 
                    PaymentUrl = paymentUrl 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized();

                var result = await _orderService.GetUserOrdersAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized();

                var result = await _orderService.GetOrderByIdAsync(id, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized();

                var result = await _orderService.CancelOrderAsync(id, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // --- Admin endpoints ---
        
        [HttpGet("admin/all")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllOrdersForAdmin()
        {
            try
            {
                var result = await _orderService.GetAllOrdersForAdminAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("admin/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetOrderByIdForAdmin(int id)
        {
            try
            {
                var result = await _orderService.GetOrderByIdAdminAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("admin/user/{userId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetOrdersByUserForAdmin(int userId)
        {
            try
            {
                var result = await _orderService.GetOrdersByUserIdAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("admin/{id}/status")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto request)
        {
            try
            {
                var result = await _orderService.UpdateOrderStatusAsync(id, request.Status);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
