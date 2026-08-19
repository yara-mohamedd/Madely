using Madely.Application.Interfaces.Repositories;
using Madely.Domain.Entities;
using Madely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Madely.Infrastructure.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly Context _context;

        public WishlistRepository(Context context)
        {
            _context = context;
        }

        public async Task<Wishlist?> GetByCustomerIdAsync(
            int customerId)
        {
            return await _context.Wishlists
                .Include(w => w.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(
                    w => w.CustomerId == customerId);
        }

        public async Task<WishlistItem?> GetItemAsync(
            int wishlistId,
            int productId)
        {
            return await _context.WishlistItems
                .FirstOrDefaultAsync(
                    x => x.WishlistId == wishlistId &&
                         x.ProductId == productId);
        }

        public async Task AddWishlistAsync(
            Wishlist wishlist)
        {
            await _context.Wishlists.AddAsync(wishlist);
        }

        public async Task AddItemAsync(
            WishlistItem item)
        {
            await _context.WishlistItems.AddAsync(item);
        }

        public void DeleteItem(
            WishlistItem item)
        {
            _context.WishlistItems.Remove(item);
        }
    }
}