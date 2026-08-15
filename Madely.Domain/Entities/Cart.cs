using System;
using System.Collections.Generic;
using System.Text;


namespace Madely.Domain.Entities
{
    public class Cart
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public AppUser Customer { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; }
            = new List<CartItem>();
    }
}
