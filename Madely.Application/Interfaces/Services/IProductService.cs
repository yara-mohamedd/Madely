using Madely.Application.DTOs.Products;
using Madely.Application.DTOs.Common;

namespace Madely.Application.Interfaces.Services;

public interface IProductService
{
    Task<PagedResult<ProductResponseDto>> GetAllAsync(
        ProductQueryDto query);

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