using System.ComponentModel.DataAnnotations;

namespace FashionApp.Frontend.ViewModels.Auth
{
    public class ProfileViewModel
    {
        public string? Email { get; set; }

        [Required(ErrorMessage = "Họ và tên là bắt buộc")]
        public string? FullName { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }

        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string? ConfirmPassword { get; set; }

        public List<FashionApp.Frontend.DTOs.Admin.OrderDto> Orders { get; set; } = new();
    }
}
