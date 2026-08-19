using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int StoreId { get; set; }

        public Store Store { get; set; } = null!;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<Review> Reviews { get; set; }
    = new List<Review>();

        public ICollection<WishlistItem> WishlistItems { get; set; }
    = new List<WishlistItem>();
    }
}
