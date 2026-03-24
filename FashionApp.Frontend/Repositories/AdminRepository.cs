using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FashionApp.Frontend.DTOs.Admin;
using Microsoft.AspNetCore.Http;

namespace FashionApp.Frontend.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminRepository(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Request.Cookies["jwt_token"];
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            AddAuthHeader();
            try 
            {
                var response = await _httpClient.GetAsync("/api/reports/dashboard-stats");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<DashboardStatsDto>() ?? new DashboardStatsDto();
                }
            }
            catch { }
            return new DashboardStatsDto();
        }

        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            AddAuthHeader();
            try 
            {
                var response = await _httpClient.GetAsync("/api/orders/admin/all");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
                }
            }
            catch { }
            return new List<OrderDto>();
        }

        public async Task<OrderDto> GetOrderByIdAsync(int id)
        {
            AddAuthHeader();
            try 
            {
                var response = await _httpClient.GetAsync($"/api/orders/admin/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<OrderDto>() ?? new OrderDto();
                }
            }
            catch { }
            return new OrderDto();
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            AddAuthHeader();
            try 
            {
                var payload = new UpdateOrderStatusDto { Status = status };
                var response = await _httpClient.PutAsJsonAsync($"/api/orders/admin/{id}/status", payload);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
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

        public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryDto request)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/categories", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<CategoryDto>();
                }
            }
            catch { }
            return null;
        }

        public async Task<bool> UpdateCategoryAsync(int id, UpdateCategoryDto request)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/categories/{id}", request);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/categories/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/products");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new List<ProductDto>();
                }
            }
            catch { }
            return new List<ProductDto>();
        }

        public async Task<ProductDto?> CreateProductAsync(CreateProductDto request)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/products", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProductDto>();
                }
            }
            catch { }
            return null;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/products/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<bool> UpdateProductAsync(int id, CreateProductDto request)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/products/{id}", request);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.GetAsync("/api/users"); // Updated from /api/auth/users
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new List<UserDto>();
                }
            }
            catch { }
            return new List<UserDto>();
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.GetAsync($"/api/users/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<UserDto>();
                }
            }
            catch { }
            return null;
        }

        public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.GetAsync($"/api/orders/admin/user/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
                }
            }
            catch { }
            return new List<OrderDto>();
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto request)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/users/{id}", request);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/users/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<bool> UploadProductImageAsync(int productId, IFormFile file, bool isPrimary = true)
        {
            AddAuthHeader();
            try
            {
                using var content = new MultipartFormDataContent();
                
                var fileContent = new StreamContent(file.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                
                content.Add(fileContent, "File", file.FileName);
                content.Add(new StringContent(productId.ToString()), "ProductId");
                content.Add(new StringContent(isPrimary.ToString().ToLower()), "IsPrimary");


                var response = await _httpClient.PostAsync("/api/files/upload-product-image", content);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }
    }
}
