using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdWithItemsAsync(int id);

        Task<IEnumerable<Order>> GetCustomerOrdersAsync(
            int customerId);

        Task AddAsync(Order order);
        Task<IEnumerable<Order>> GetSellerOrdersAsync(int sellerId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
    }

}