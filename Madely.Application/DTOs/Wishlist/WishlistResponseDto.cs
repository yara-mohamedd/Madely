namespace Madely.Application.DTOs.Wishlist
{
    public class WishlistResponseDto
    {
        public int Id { get; set; }

        public List<WishlistItemResponseDto> Items { get; set; }
            = new();
    }

    public class WishlistItemResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime AddedAt { get; set; }
    }
}