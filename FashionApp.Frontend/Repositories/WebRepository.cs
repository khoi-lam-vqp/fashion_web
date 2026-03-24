using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FashionApp.Frontend.DTOs.Admin;
using FashionApp.Frontend.DTOs.Order;

namespace FashionApp.Frontend.Repositories
{
    public class WebRepository : IWebRepository
    {
        private readonly HttpClient _httpClient;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public WebRepository(HttpClient httpClient, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Request.Cookies["jwt_token"];
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/categories");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
                }
            }
            catch { }
            return new List<CategoryDto>();
        }

        public async Task<List<ProductDto>> GetNewArrivalsAsync(int limit)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/new-arrivals?limit={limit}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new List<ProductDto>();
                }
            }
            catch { }
            return new List<ProductDto>();
        }

        public async Task<List<ProductDto>> GetBestSellersAsync(int limit)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/best-sellers?limit={limit}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new List<ProductDto>();
                }
            }
            catch { }
            return new List<ProductDto>();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProductDto>();
                }
            }
            catch { }
            return null;
        }

        public async Task<List<ProductDto>> GetProductsByCategoryAsync(string? category)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products?category={category}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new List<ProductDto>();
                }
            }
            catch { }
            return new List<ProductDto>();
        }

        public async Task<List<ProductDto>> SearchProductsAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/search?q={Uri.EscapeDataString(query)}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new List<ProductDto>();
                }
            }
            catch { }
            return new List<ProductDto>();
        }

        public async Task<ProductDto?> GetProductByVariantIdAsync(int variantId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/variant/{variantId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProductDto>();
                }
            }
            catch { }
            return null;
        }

        public async Task<CheckoutResponseDto?> CheckoutAsync(CheckoutDto request)
        {
            AddAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("/api/Orders/checkout", request);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<CheckoutResponseDto>();
            }
            return null;
        }

        public async Task<string> CreatePaymentAsync(VNPayRequestModel model)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/payment/create", model);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<VNPayUrlResponse>();
                return result?.Url ?? "";
            }
            return "";
        }

        public async Task<VNPayResponseModel> GetPaymentResultAsync(string queryString)
        {
            return await _httpClient.GetFromJsonAsync<VNPayResponseModel>($"/api/payments/vnpay-return{queryString}") ?? new VNPayResponseModel { Success = false };
        }

        public async Task<List<OrderDto>> GetMyOrdersAsync()
        {
            AddAuthHeader();
            try
            {
                return await _httpClient.GetFromJsonAsync<List<OrderDto>>("api/orders") ?? new List<OrderDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching orders: {ex.Message}");
                return new List<OrderDto>();
            }
        }

        public async Task<OrderDto?> GetOrderDetailAsync(int id)
        {
            AddAuthHeader();
            try
            {
                return await _httpClient.GetFromJsonAsync<OrderDto>($"api/orders/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching order detail {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CancelOrderAsync(int id)
        {
            AddAuthHeader(); // Ensure auth header is added for user-specific order cancellation
            var response = await _httpClient.PutAsync($"api/orders/{id}/cancel", null);
            return response.IsSuccessStatusCode;
        }
    }

    public class VNPayUrlResponse
    {
        public string Url { get; set; }
    }
}
