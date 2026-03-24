using System.Collections.Generic;

namespace FashionApp.Frontend.DTOs.Order
{
    public class CheckoutDto
    {
        public string ShippingAddress { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty; // "COD" or "VNPAY"
        public List<CheckoutItemDto> Items { get; set; } = new List<CheckoutItemDto>();
    }

    public class CheckoutItemDto
    {
        public int VariantId { get; set; }
        public int Quantity { get; set; }
    }

    public class CheckoutResponseDto
    {
        public OrderResponseDto Order { get; set; } = new OrderResponseDto();
        public string? PaymentUrl { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
    }
}
