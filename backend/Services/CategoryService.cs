using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.DTOs.Category;
using FashionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.ParentId == null) // Get top level Categories
                .ToListAsync();

            return categories.Select(c => MapToDto(c)).ToList();
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) throw new Exception("Category not found.");

            return MapToDto(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto request)
        {
            var category = new Category
            {
                Name = request.Name,
                Slug = request.Slug,
                ParentId = request.ParentId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return MapToDto(category);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategoryDto request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new Exception("Category not found.");

            category.Name = request.Name;
            category.Slug = request.Slug;
            category.ParentId = request.ParentId;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return MapToDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new Exception("Category not found.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }

        private CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                ParentId = category.ParentId,
                SubCategories = category.SubCategories?.Select(c => MapToDto(c)).ToList() ?? new List<CategoryDto>()
            };
        }
    }
}
