using System;

namespace FashionApp.Frontend.DTOs.Admin
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        public PaymentDetailDto? Payment { get; set; }
    }

    public class OrderItemDto
    {
        public int VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal? PriceAtPurchase { get; set; }
        public string? ProductName { get; set; }
        public string? Color { get; set; }
        public string? Size { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class PaymentDetailDto
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
    
    public class UpdateOrderStatusDto 
    {
        public string Status { get; set; } = string.Empty;
    }
}
