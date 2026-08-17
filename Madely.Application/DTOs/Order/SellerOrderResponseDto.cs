using Madely.Domain.Enums;

namespace Madely.Application.DTOs.Order
{
    public class SellerOrderResponseDto
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public OrderStatus Status { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public decimal SellerTotalAmount { get; set; }

        public List<SellerOrderItemResponseDto> Items { get; set; }
            = new();
    }

    public class SellerOrderItemResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}