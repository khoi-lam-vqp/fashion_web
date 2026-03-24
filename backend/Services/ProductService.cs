using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.DTOs.Product;
using FashionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) throw new Exception("Product not found.");

            return MapToDto(product);
        }

        public async Task<List<ProductDto>> GetBestSellersAsync(int limit)
        {
            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .OrderByDescending(p => p.SalesCount)
                .Take(limit)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<List<ProductDto>> GetNewArrivalsAsync(int limit)
        {
            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .Take(limit)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto> GetProductByVariantIdAsync(int variantId)
        {
            var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.Id == variantId);
            if (variant == null) throw new Exception("Variant not found.");

            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == variant.ProductId);

            if (product == null) throw new Exception("Product not found.");

            return MapToDto(product);
        }

        public async Task<List<ProductDto>> GetProductsByCategoryAsync(string? categorySlug)
        {
            if (string.IsNullOrEmpty(categorySlug))
                return await GetAllProductsAsync();

            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.Slug == categorySlug);

            if (category == null) return new List<ProductDto>();

            var categoryIds = new List<int> { category.Id };
            categoryIds.AddRange(category.SubCategories.Select(sc => sc.Id));

            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Where(p => categoryIds.Contains(p.CategoryId))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<List<ProductDto>> SearchProductsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<ProductDto>();

            var products = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Where(p => p.Name.Contains(query) || p.Description.Contains(query))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto request)
        {
            // Verify category
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);
            if (!categoryExists) throw new Exception("Category does not exist.");

            var product = new Product
            {
                CategoryId = request.CategoryId,
                Name = request.Name,
                Description = request.Description,
                BasePrice = request.BasePrice,
                SalesCount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Variants = request.Variants.Select(v => new ProductVariant
                {
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    PriceModifier = v.PriceModifier
                }).ToList()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto request)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) throw new Exception("Product not found.");

            product.Name = request.Name;
            product.Description = request.Description;
            product.BasePrice = request.BasePrice;
            product.UpdatedAt = DateTime.UtcNow;

            // Đồng bộ hoá Biến thể (Variants Sync)
            var currentVariants = product.Variants.ToList();
            var incomingSkus = request.Variants.Select(v => v.Sku).ToList();

            // 1. Xoá những biến thể không còn trong danh sách mới
            var variantsToRemove = currentVariants.Where(cv => !incomingSkus.Contains(cv.Sku)).ToList();
            foreach (var v in variantsToRemove)
            {
                _context.ProductVariants.Remove(v);
            }

            // 2. Cập nhật hoặc Thêm mới
            foreach (var vDto in request.Variants)
            {
                var existing = currentVariants.FirstOrDefault(cv => cv.Sku == vDto.Sku);
                if (existing != null)
                {
                    // Cập nhật thông tin hiện có
                    existing.Color = vDto.Color;
                    existing.Size = vDto.Size;
                    existing.StockQuantity = vDto.StockQuantity;
                    existing.PriceModifier = vDto.PriceModifier;
                }
                else
                {
                    // Thêm mới hoàn toàn
                    product.Variants.Add(new ProductVariant
                    {
                        ProductId = product.Id,
                        Color = vDto.Color,
                        Size = vDto.Size,
                        Sku = vDto.Sku,
                        StockQuantity = vDto.StockQuantity,
                        PriceModifier = vDto.PriceModifier
                    });
                }
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) throw new Exception("Product not found.");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }

        private ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Description = product.Description,
                BasePrice = product.BasePrice,
                SalesCount = product.SalesCount,
                CreatedAt = product.CreatedAt,
                Variants = product.Variants?.Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    Color = v.Color,
                    Size = v.Size,
                    Sku = v.Sku,
                    StockQuantity = v.StockQuantity,
                    PriceModifier = v.PriceModifier
                }).ToList() ?? new List<ProductVariantDto>(),
                Images = product.Images?.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary,
                    SortOrder = i.SortOrder,
                    VariantId = i.VariantId
                }).ToList() ?? new List<ProductImageDto>()
            };
        }
    }
}
