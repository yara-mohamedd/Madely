using Madely.Application.DTOs.Products;

namespace Madely.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();

        Task<ProductResponseDto?> GetByIdAsync(int id);

        Task CreateProductAsync(
            CreateProductDto dto,
            int sellerId);

        Task UpdateProductAsync(
            int id,
            UpdateProductDto dto,
            int sellerId);

        Task DeleteProductAsync(
            int id,
            int sellerId);
    }
}