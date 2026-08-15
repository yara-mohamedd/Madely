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
        Task<int> CompleteAsync();
        }
    
}
