using System.Collections.Generic;
using System.Threading.Tasks;
using FashionApp.Frontend.DTOs.Admin;

namespace FashionApp.Frontend.Repositories
{
    public interface IAdminRepository
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<List<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto> GetOrderByIdAsync(int id);
        Task<bool> UpdateOrderStatusAsync(int id, string status);
        
        // Catalog Management
        Task<List<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> CreateCategoryAsync(CreateCategoryDto request);
        Task<bool> UpdateCategoryAsync(int id, UpdateCategoryDto request);
        Task<bool> DeleteCategoryAsync(int id);
        
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> CreateProductAsync(CreateProductDto request);
        Task<bool> UpdateProductAsync(int id, CreateProductDto request);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> UploadProductImageAsync(int productId, Microsoft.AspNetCore.Http.IFormFile file, bool isPrimary = true);

        // User Management
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<List<OrderDto>> GetUserOrdersAsync(int userId);
        Task<bool> UpdateUserAsync(int id, UpdateUserDto request);
        Task<bool> DeleteUserAsync(int id);
    }
}
