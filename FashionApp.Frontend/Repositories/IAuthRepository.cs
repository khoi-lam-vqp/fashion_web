using FashionApp.Frontend.ViewModels.Auth;

namespace FashionApp.Frontend.Repositories
{
    public interface IAuthRepository
    {
        Task<AuthResponseViewModel> LoginAsync(LoginViewModel model);
        Task<AuthResponseViewModel> RegisterAsync(RegisterViewModel model);
        Task<ProfileViewModel?> GetProfileAsync();
        Task<bool> UpdateProfileAsync(ProfileViewModel model);
    }
}
