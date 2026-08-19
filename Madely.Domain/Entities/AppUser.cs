using Microsoft.AspNetCore.Identity;

namespace Madely.Domain.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Store? Store { get; set; }
        public Cart? Cart { get; set; }
        public ICollection<Order> Orders { get; set; }
    = new List<Order>();

        public ICollection<Review> Reviews { get; set; }
    = new List<Review>();

        public Wishlist? Wishlist { get; set; }

    }
}