using System.Collections.Generic;
using System.Threading.Tasks;
using FashionApp.DTOs.Product;

namespace FashionApp.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<List<ProductDto>> GetProductsByCategoryAsync(string? categorySlug);
        Task<List<ProductDto>> SearchProductsAsync(string query);
        
        // Trang chủ: Bán chạy & Mới nhất
        Task<List<ProductDto>> GetBestSellersAsync(int limit);
        Task<List<ProductDto>> GetNewArrivalsAsync(int limit);
        Task<ProductDto> GetProductByVariantIdAsync(int variantId);
        
        Task<ProductDto> CreateProductAsync(CreateProductDto request);
        Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto request);
        Task<bool> DeleteProductAsync(int id);
    }
}
