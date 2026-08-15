using Madely.Application.DTOs.Cart;

namespace Madely.Application.Interfaces.Services
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(int customerId);

        Task AddToCartAsync(
            int customerId,
            AddToCartDto dto);

        Task UpdateItemAsync(
            int customerId,
            int productId,
            UpdateCartItemDto dto);

        Task RemoveItemAsync(
            int customerId,
            int productId);
    }
}