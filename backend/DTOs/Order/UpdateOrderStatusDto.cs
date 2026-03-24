using System.ComponentModel.DataAnnotations;

namespace FashionApp.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // "pending", "shipping", "delivered", "cancelled"
    }
}
