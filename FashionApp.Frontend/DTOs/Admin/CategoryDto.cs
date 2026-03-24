using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FashionApp.Frontend.DTOs.Admin
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public string Slug { get; set; } = string.Empty;
        public List<CategoryDto>? SubCategories { get; set; } = new List<CategoryDto>();
        public int Level { get; set; } = 0;
    }

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Đường dẫn (Slug) là bắt buộc")]
        public string Slug { get; set; } = string.Empty;
        
        public int? ParentId { get; set; }
    }

    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Đường dẫn (Slug) là bắt buộc")]
        public string Slug { get; set; } = string.Empty;
        
        public int? ParentId { get; set; }
    }
}
