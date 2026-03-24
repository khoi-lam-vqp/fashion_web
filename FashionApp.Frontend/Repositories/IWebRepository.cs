using System.Collections.Generic;
using System.Threading.Tasks;
using FashionApp.Frontend.DTOs.Admin;
using FashionApp.Frontend.DTOs.Order;

namespace FashionApp.Frontend.Repositories
{
    public interface IWebRepository
    {
        Task<List<CategoryDto>> GetCategoriesAsync();
        Task<List<ProductDto>> GetNewArrivalsAsync(int limit);
        Task<List<ProductDto>> GetBestSellersAsync(int limit);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<List<ProductDto>> GetProductsByCategoryAsync(string? category);
        Task<List<ProductDto>> SearchProductsAsync(string query);
        Task<ProductDto?> GetProductByVariantIdAsync(int variantId);
        Task<CheckoutResponseDto?> CheckoutAsync(CheckoutDto request);
        Task<string> CreatePaymentAsync(VNPayRequestModel model);
        Task<VNPayResponseModel> GetPaymentResultAsync(string queryString);
        Task<List<OrderDto>> GetMyOrdersAsync();
        Task<OrderDto?> GetOrderDetailAsync(int id);
        Task<bool> CancelOrderAsync(int id);
    }

    public class VNPayRequestModel
    {
        public int OrderId { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
        public double Amount { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }

    public class VNPayResponseModel
    {
        public bool Success { get; set; }
        public string PaymentMethod { get; set; }
        public string OrderDescription { get; set; }
        public string OrderId { get; set; }
        public string PaymentId { get; set; }
        public string TransactionId { get; set; }
        public string Token { get; set; }
        public string VNPayResponseCode { get; set; }
    }
}
