using System.Threading.Tasks;
using FashionApp.DTOs.Auth;

namespace FashionApp.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto request);
        Task<AuthResponseDto> LoginAsync(LoginDto request);
        Task<AuthResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto request);
        Task<AuthResponseDto> UpdateUserByAdminAsync(int userId, UpdateProfileDto request);
        Task<UserProfileDto> GetProfileAsync(int userId);
        Task<List<UserProfileDto>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(int userId);
    }
}
