using Madely.Application.Interfaces.Repositories;
using Madely.Domain.Entities;
using Madely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Madely.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly Context _context;

        public ReviewRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetByProductIdAsync(
            int productId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Review?> GetByProductAndCustomerAsync(
            int productId,
            int customerId)
        {
            return await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.ProductId == productId &&
                    r.CustomerId == customerId);
        }

        public async Task<bool> CustomerPurchasedProductAsync(
            int customerId,
            int productId)
        {
            return await _context.OrderItems
                .AnyAsync(oi =>
                    oi.ProductId == productId &&
                    oi.Order.CustomerId == customerId &&
                    oi.Order.Status !=
                        Domain.Enums.OrderStatus.Cancelled);
        }

        public async Task AddAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
        }

        public void Update(Review review)
        {
            _context.Reviews.Update(review);
        }

        public void Delete(Review review)
        {
            _context.Reviews.Remove(review);
        }
    }
}