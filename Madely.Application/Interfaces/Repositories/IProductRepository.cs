using Madely.Application.DTOs.Products;
using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)>
        GetPagedAsync(ProductQueryDto query);

    Task<Product?> GetByIdAsync(int id);

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);
}