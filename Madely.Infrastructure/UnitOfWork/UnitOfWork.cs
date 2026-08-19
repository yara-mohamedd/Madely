using Madely.Application.Interfaces.Repositories;
using Madely.Domain.Entities;
using Madely.Infrastructure.Persistence;
using Madely.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Context _context;

        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Store> Stores { get; }
        public IGenericRepository<Cart> Carts { get; }

        public IGenericRepository<CartItem> CartItems { get; }
        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<AppUser> Users { get; }
        public ICartRepository CartRepository { get; }
        public IGenericRepository<Order> Orders { get; }
        public IProductRepository ProductRepository { get; }
        public IGenericRepository<OrderItem> OrderItems { get; }

        public IOrderRepository OrderRepository { get; }
        public IReviewRepository ReviewRepository { get; }

        public IWishlistRepository WishlistRepository { get; }

        public UnitOfWork(Context context)
        {
            _context = context;

            Stores = new GenericRepository<Store>(context);

            ProductRepository = new ProductRepository(context);

            Categories = new GenericRepository<Category>(context);

            Products = new GenericRepository<Product>(context);

            Users = new GenericRepository<AppUser>(context);
            Carts = new GenericRepository<Cart>(context);

            CartRepository = new CartRepository(context);
            CartItems = new GenericRepository<CartItem>(context);

            Orders = new GenericRepository<Order>(context);

            OrderItems = new GenericRepository<OrderItem>(context);


            OrderRepository = new OrderRepository(context);

            ReviewRepository = new ReviewRepository(context);

            WishlistRepository = new WishlistRepository(context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    

       
    }
}
