namespace Madely.Domain.Entities
{
    public class Wishlist
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public AppUser Customer { get; set; } = null!;

        public ICollection<WishlistItem> Items { get; set; }
            = new List<WishlistItem>();
    }
}