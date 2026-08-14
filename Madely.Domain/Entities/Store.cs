using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Domain.Entities
{
    public class Store
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? LogoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int SellerId { get; set; }


        public AppUser Seller { get; set; } = null!;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
