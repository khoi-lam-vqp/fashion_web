using System.Collections.Generic;
using System.Threading.Tasks;
using FashionApp.DTOs.Order;

namespace FashionApp.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(int userId, CheckoutDto request);
        Task<OrderDto> GetOrderByIdAsync(int id, int userId);
        Task<List<OrderDto>> GetUserOrdersAsync(int userId);
        
        // Admin endpoints
        Task<List<OrderDto>> GetAllOrdersForAdminAsync();
        Task<OrderDto> GetOrderByIdAdminAsync(int id);
        Task<List<OrderDto>> GetOrdersByUserIdAsync(int userId);
        Task<OrderDto> UpdateOrderStatusAsync(int id, string status);
        Task<OrderDto> CancelOrderAsync(int id, int userId);
    }
}
