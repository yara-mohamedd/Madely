using Madely.Application.DTOs.Products;
using Madely.Application.Interfaces.Repositories;
using Madely.Domain.Entities;
using Madely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Madely.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly Context _context;
    private readonly DbSet<Product> _dbSet;

    public ProductRepository(Context context)
    {
        _context = context;
        _dbSet = context.Set<Product>();
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)>
        GetPagedAsync(ProductQueryDto query)
    {
        IQueryable<Product> products = _dbSet.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            products = products.Where(p =>
                p.Name.Contains(search) ||
                p.Description.Contains(search));
        }

        if (query.CategoryId.HasValue)
        {
            products = products.Where(p =>
                p.CategoryId == query.CategoryId.Value);
        }

        if (query.StoreId.HasValue)
        {
            products = products.Where(p =>
                p.StoreId == query.StoreId.Value);
        }

        if (query.MinPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price <= query.MaxPrice.Value);
        }

        products = products.OrderByDescending(p => p.CreatedAt);

        var totalCount = await products.CountAsync();

        var items = await products
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        await _dbSet.AddAsync(product);
    }

    public void Update(Product product)
    {
        _dbSet.Update(product);
    }

    public void Delete(Product product)
    {
        _dbSet.Remove(product);
    }
}