using Madely.Domain.Entities;

namespace Madely.Application.Interfaces.Repositories
{
    public interface IWishlistRepository
    {
        Task<Wishlist?> GetByCustomerIdAsync(
            int customerId);

        Task<WishlistItem?> GetItemAsync(
            int wishlistId,
            int productId);

        Task AddWishlistAsync(
            Wishlist wishlist);

        Task AddItemAsync(
            WishlistItem item);

        void DeleteItem(
            WishlistItem item);
    }
}