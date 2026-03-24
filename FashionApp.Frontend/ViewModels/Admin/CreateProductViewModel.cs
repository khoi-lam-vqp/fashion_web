using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FashionApp.Frontend.ViewModels.Admin
{
    public class CreateProductViewModel
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Giá bán là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
        public decimal BasePrice { get; set; }

        public List<IFormFile>? ImageFiles { get; set; } = new List<IFormFile>();

        public List<ProductVariantViewModel> Variants { get; set; } = new List<ProductVariantViewModel>();
    }

    public class ProductVariantViewModel
    {
        [Required(ErrorMessage = "Màu sắc là bắt buộc")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kích cỡ là bắt buộc")]
        public string Size { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU là bắt buộc")]
        public string Sku { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không được âm")]
        public int StockQuantity { get; set; }

        public decimal PriceModifier { get; set; } = 0;
    }
}
