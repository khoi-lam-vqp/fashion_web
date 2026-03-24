using System.Net.Http.Json;
using FashionApp.Frontend.ViewModels.Auth;

namespace FashionApp.Frontend.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly HttpClient _httpClient;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public AuthRepository(HttpClient httpClient, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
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

        public async Task<ProfileViewModel?> GetProfileAsync()
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.GetAsync("/api/auth/profile");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProfileViewModel>();
                }
            }
            catch { }
            return null;
        }

        public async Task<bool> UpdateProfileAsync(ProfileViewModel model)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PutAsJsonAsync("/api/auth/profile", new { 
                    model.FullName, 
                    model.Phone, 
                    model.Address,
                    model.Email,
                    model.Password
                });
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        public async Task<AuthResponseViewModel> LoginAsync(LoginViewModel model)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/auth/login", new { model.Email, model.Password });
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResponseViewModel>();
                    if (result != null) result.Success = true;
                    return result ?? new AuthResponseViewModel { Success = false, Message = "Lỗi phản hồi từ server" };
                }
                
                var errorString = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(errorString))
                {
                    errorString = $"Lỗi kết nối API Server ({response.StatusCode}).";
                }
                return new AuthResponseViewModel { Success = false, Message = errorString };
            }
            catch (Exception ex)
            {
                return new AuthResponseViewModel { Success = false, Message = ex.Message };
            }
        }

        public async Task<AuthResponseViewModel> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                var requestData = new {
                    model.FullName,
                    model.Email,
                    model.Password,
                    model.Phone,
                    model.Address,
                    Role = "customer"
                };
                
                var response = await _httpClient.PostAsJsonAsync("/api/auth/register", requestData);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResponseViewModel>();
                    if (result != null) result.Success = true;
                    return result ?? new AuthResponseViewModel { Success = false, Message = "Lỗi phản hồi từ server" };
                }
                
                var errorString = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(errorString))
                {
                    errorString = $"Lỗi kết nối API Server ({response.StatusCode}).";
                }
                return new AuthResponseViewModel { Success = false, Message = $"Đăng ký thất bại: {errorString}" };
            }
            catch (Exception ex)
            {
                return new AuthResponseViewModel { Success = false, Message = ex.Message };
            }
        }
    }
}
