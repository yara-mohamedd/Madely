using Madely.Domain.Enums;

namespace Madely.Application.DTOs.Order
{
    public class OrderResponseDto
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public List<OrderItemResponseDto> Items { get; set; }
            = new();
    }
}