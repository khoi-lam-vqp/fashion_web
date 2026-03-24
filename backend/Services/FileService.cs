using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.DTOs.Product;
using FashionApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FashionApp.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public FileService(IWebHostEnvironment env, AppDbContext context, IConfiguration config)
        {
            _env = env;
            _context = context;
            _config = config;
        }

        public async Task<ProductImage> UploadProductImageAsync(UploadImageDto request)
        {
            // Verify product exists
            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null) throw new Exception("Product not found.");

            // Verify variant if provided
            if (request.VariantId.HasValue)
            {
                var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.Id == request.VariantId && v.ProductId == request.ProductId);
                if (variant == null) throw new Exception("Variant does not belong to this product or not found.");
            }

            var externalPath = _config["ExternalStorage:ImagesPath"];
            var uploadsFolder = !string.IsNullOrEmpty(externalPath) 
                ? externalPath 
                : Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + request.File.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            // Route static /images/
            var dbPath = $"/images/{uniqueFileName}";

            var productImage = new ProductImage
            {
                ProductId = request.ProductId,
                VariantId = request.VariantId,
                ImageUrl = dbPath,
                IsPrimary = request.IsPrimary,
                SortOrder = 0
            };

            // Remove other primary flags if this is set to primary
            if (request.IsPrimary)
            {
                var existingPrimaries = await _context.ProductImages.Where(x => x.ProductId == request.ProductId && x.IsPrimary).ToListAsync();
                foreach(var img in existingPrimaries)
                {
                    img.IsPrimary = false;
                }
            }

            _context.ProductImages.Add(productImage);
            await _context.SaveChangesAsync();

            return productImage;
        }
    }
}
