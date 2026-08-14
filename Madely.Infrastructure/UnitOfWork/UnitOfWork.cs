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

        public IGenericRepository<Product> Products { get; }
        public IGenericRepository<AppUser> Users { get; }

        public UnitOfWork(Context context)
        {
            _context = context;

            Stores = new GenericRepository<Store>(context);


            Categories = new GenericRepository<Category>(context);

            Products = new GenericRepository<Product>(context);

            Users = new GenericRepository<AppUser>(context);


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
