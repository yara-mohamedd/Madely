using Madely.Application.DTOs.Order;

namespace Madely.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CheckoutAsync(int customerId);

        Task<IEnumerable<OrderResponseDto>> GetMyOrdersAsync(
            int customerId);

        Task<OrderResponseDto?> GetByIdAsync(
            int orderId,
            int customerId);

        Task CancelAsync(
            int orderId,
            int customerId);
    }
}