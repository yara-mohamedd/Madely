using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.DTOs.Cart
{
    public class CartResponseDto
    {
        public int Id { get; set; }

        public List<CartItemResponseDto> Items { get; set; }
            = new();

        public decimal TotalPrice { get; set; }
    }

    public class CartItemResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }
    }
}

