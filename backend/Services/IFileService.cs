using System.Threading.Tasks;
using FashionApp.DTOs.Product;
using FashionApp.Models;

namespace FashionApp.Services
{
    public interface IFileService
    {
        Task<ProductImage> UploadProductImageAsync(UploadImageDto request);
    }
}
