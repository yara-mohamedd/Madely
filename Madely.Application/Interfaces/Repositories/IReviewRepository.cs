using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByProductIdAsync(
            int productId);

        Task<Review?> GetByIdAsync(
            int id);

        Task<Review?> GetByProductAndCustomerAsync(
            int productId,
            int customerId);

        Task<bool> CustomerPurchasedProductAsync(
            int customerId,
            int productId);

        Task AddAsync(Review review);

        void Update(Review review);

        void Delete(Review review);
    }
}