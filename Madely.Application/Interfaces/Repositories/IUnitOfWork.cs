using Madely.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Madely.Application.Interfaces.Repositories
{
   
        public interface IUnitOfWork : IDisposable
        {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Store> Stores { get; }
        IGenericRepository<Product> Products { get; }

        ICartRepository CartRepository { get; }
        IGenericRepository<AppUser> Users { get; }

        IGenericRepository<Cart> Carts { get; }

        IGenericRepository<CartItem> CartItems { get; }
        IGenericRepository<Order> Orders { get; }

        IGenericRepository<OrderItem> OrderItems { get; }

        IOrderRepository OrderRepository { get; }
        IProductRepository ProductRepository { get; }
        Task<int> CompleteAsync();

        IReviewRepository ReviewRepository { get; }

        IWishlistRepository WishlistRepository { get; }
    }
    
}
