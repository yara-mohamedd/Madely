using Madely.Application.DTOs.Wishlist;

namespace Madely.Application.Interfaces.Services
{
    public interface IWishlistService
    {
        Task<WishlistResponseDto>
            GetMyWishlistAsync(int customerId);

        Task AddToWishlistAsync(
            int customerId,
            int productId);

        Task RemoveFromWishlistAsync(
            int customerId,
            int productId);
    }
}