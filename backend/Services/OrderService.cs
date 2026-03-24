using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.DTOs.Order;
using FashionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CheckoutDto request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    UserId = userId,
                    Status = "pending",
                    ShippingAddress = $"{request.ShippingAddress} (Email: {request.Email})",
                    ShippingPhone = request.ShippingPhone,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    TotalPrice = 0,
                    OrderItems = new List<OrderItem>()
                };

                decimal total = 0;

                foreach (var item in request.Items)
                {
                    var variant = await _context.ProductVariants
                        .Include(v => v.Product)
                        .FirstOrDefaultAsync(v => v.Id == item.VariantId);

                    if (variant == null)
                        throw new Exception($"Variant {item.VariantId} not found.");

                    if (variant.Product == null)
                        throw new Exception($"Product for variant {item.VariantId} not found.");

                    if (variant.StockQuantity < item.Quantity)
                        throw new Exception($"Product {variant.Product.Name} (Size: {variant.Size}, Color: {variant.Color}) is out of stock. Only {variant.StockQuantity} left.");

                    variant.StockQuantity -= item.Quantity;
                    variant.Product.SalesCount += item.Quantity;
                    variant.Product.UpdatedAt = DateTime.UtcNow;

                    var price = variant.Product.BasePrice + variant.PriceModifier;
                    var itemTotal = price * item.Quantity;

                    total += itemTotal;

                    order.OrderItems.Add(new OrderItem
                    {
                        VariantId = item.VariantId,
                        Quantity = item.Quantity,
                        PriceAtPurchase = price
                    });
                }

                order.TotalPrice = total;

                var payment = new Payment
                {
                    PaymentMethod = request.PaymentMethod.ToLower(),
                    Amount = total,
                    Status = "pending",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                order.Payments = new List<Payment> { payment };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOrderByIdAsync(order.Id, userId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<OrderDto> GetOrderByIdAsync(int id, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Variant)
                    .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) throw new Exception("Order not found or access denied.");

            return MapToDto(order);
        }

        public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Variant)
                    .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<List<OrderDto>> GetAllOrdersForAdminAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Variant)
                    .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto> GetOrderByIdAdminAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Variant)
                    .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) throw new Exception("Order not found.");

            return MapToDto(order);
        }

        public async Task<List<OrderDto>> GetOrdersByUserIdAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Variant)
                    .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(int id, string status)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Variant)
                .ThenInclude(v => v.Product)
                .ThenInclude(p => p.Images)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) throw new Exception("Order not found.");

            var allowedStatuses = new[] { "pending", "shipping", "delivered", "cancelled" };
            if (!allowedStatuses.Contains(status.ToLower()))
                 throw new Exception("Invalid status.");

            // Logic hoàn trả tồn kho nếu huỷ (mà trước đó chưa huỷ)
            if (status.ToLower() == "cancelled" && order.Status != "cancelled")
            {
                if (order.OrderItems != null)
                {
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Variant != null)
                        {
                            item.Variant.StockQuantity += item.Quantity;
                            if (item.Variant.Product != null)
                            {
                                item.Variant.Product.SalesCount -= item.Quantity;
                            }
                        }
                    }
                }
            }

            order.Status = status.ToLower();
            order.UpdatedAt = DateTime.UtcNow;

            _context.Update(order);
            await _context.SaveChangesAsync();

            return MapToDto(order);
        }

        public async Task<OrderDto> CancelOrderAsync(int id, int userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null) throw new Exception("Order not found or access denied.");

            if (order.Status.ToLower() != "pending")
                throw new Exception("Only pending orders can be cancelled.");

            return await UpdateOrderStatusAsync(id, "cancelled");
        }

        private OrderDto MapToDto(Order order)
        {
            var payment = order.Payments?.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId ?? 0,
                TotalPrice = order.TotalPrice,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                ShippingPhone = order.ShippingPhone,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems?.Select(i => new OrderItemDto
                {
                    VariantId = i.VariantId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase,
                    ProductName = i.Variant?.Product?.Name,
                    Color = i.Variant?.Color,
                    Size = i.Variant?.Size,
                    ImageUrl = i.Variant?.Product?.Images?.FirstOrDefault(img => img.IsPrimary)?.ImageUrl ?? i.Variant?.Product?.Images?.FirstOrDefault()?.ImageUrl
                }).ToList() ?? new List<OrderItemDto>(),
                Payment = payment == null ? null : new PaymentDto
                {
                    PaymentMethod = payment.PaymentMethod,
                    TransactionId = payment.TransactionId,
                    Amount = payment.Amount,
                    Status = payment.Status
                }
            };
        }
    }
}
