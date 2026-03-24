using System.ComponentModel.DataAnnotations;

namespace FashionApp.Frontend.DTOs.Admin
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Họ và tên là bắt buộc")]
        [StringLength(100)]
        public string? FullName { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Address { get; set; }
        public string? Password { get; set; }
    }
}
