using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartWithItemsAsync(int customerId);

        Task<CartItem?> GetCartItemAsync(
            int cartId,
            int productId);

        Task AddItemAsync(CartItem item);

        void UpdateItem(CartItem item);

        void DeleteItem(CartItem item);
    }
}