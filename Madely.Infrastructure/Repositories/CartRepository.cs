using Madely.Application.Interfaces.Repositories;
using Madely.Domain.Entities;
using Madely.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Madely.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly Context _context;

        public CartRepository(Context context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartWithItemsAsync(
            int customerId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c =>
                    c.CustomerId == customerId);
        }

        public async Task<CartItem?> GetCartItemAsync(
            int cartId,
            int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(x =>
                    x.CartId == cartId &&
                    x.ProductId == productId);
        }

        public async Task AddItemAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
        }

        public void UpdateItem(CartItem item)
        {
            _context.CartItems.Update(item);
        }

        public void DeleteItem(CartItem item)
        {
            _context.CartItems.Remove(item);
        }
    }
}