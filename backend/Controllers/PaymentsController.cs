using System;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IVNPayService _vnPayService;

        public PaymentsController(AppDbContext context, IVNPayService vnPayService)
        {
            _context = context;
            _vnPayService = vnPayService;
        }

        [HttpGet("vnpay-ipn")]
        public async Task<IActionResult> VNPayIPN()
        {
            // The Webhook from VNPay to update status automatically based on signature.
            var isValidSignature = _vnPayService.ValidateSignature(Request.Query);

            if (!isValidSignature)
                return Ok(new { RspCode = "97", Message = "Invalid Signature" });

            var vnp_ResponseCode = Request.Query["vnp_ResponseCode"].ToString();
            var orderIdStr = Request.Query["vnp_TxnRef"].ToString();
            var transactionNo = Request.Query["vnp_TransactionNo"].ToString();

            if (!int.TryParse(orderIdStr, out int orderId))
                return Ok(new { RspCode = "01", Message = "Order Not Found" });

            var order = await _context.Orders
                .Include(o => o.Payments)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Variant)
                .ThenInclude(v => v.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return Ok(new { RspCode = "01", Message = "Order Not Found" });

            var payment = order.Payments?.OrderByDescending(p => p.CreatedAt).FirstOrDefault();
            if (payment == null)
                return Ok(new { RspCode = "02", Message = "Payment Not Found" });

            if (order.Status != "pending")
                return Ok(new { RspCode = "02", Message = "Order already confirmed" });

            if (vnp_ResponseCode == "00")
            {
                // Giao dịch thành công
                order.Status = "shipping"; // Chuyển sang chờ giao
                payment.Status = "success";
                payment.TransactionId = transactionNo;
                payment.UpdatedAt = DateTime.UtcNow;

                _context.Update(order);
                await _context.SaveChangesAsync();
                
                return Ok(new { RspCode = "00", Message = "Confirm Success" });
            }
            else
            {
                // Giao dịch lỗi: Đơn vị VNPAY báo lỗi thẻ => Huỷ đơn => Nhả Tồn Kho (Reverse)
                order.Status = "cancelled";
                payment.Status = "failed";
                payment.UpdatedAt = DateTime.UtcNow;
                
                if (order.OrderItems != null)
                {
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Variant != null)
                        {
                            item.Variant.StockQuantity += item.Quantity; // Phục hồi kho
                            if (item.Variant.Product != null)
                            {
                                item.Variant.Product.SalesCount -= item.Quantity; // Trừ bớt lượt Sale đã cộng tạm
                            }
                        }
                    }
                }

                _context.Update(order);
                await _context.SaveChangesAsync();

                return Ok(new { RspCode = "00", Message = "Confirm Success (Failed Transaction Handled)" });
            }
        }

        [HttpGet("vnpay-return")]
        public IActionResult VNPayReturn()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);
            return Ok(response);
        }
    }
}
