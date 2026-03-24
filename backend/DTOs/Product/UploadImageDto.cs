using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FashionApp.DTOs.Product
{
    public class UploadImageDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;
        [Required]
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public bool IsPrimary { get; set; } = false;
    }
}
