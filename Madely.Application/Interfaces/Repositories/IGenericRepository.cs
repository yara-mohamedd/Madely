using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Madely.Application.Interfaces.Repositories
{
    public interface IGenericRepository <T> where T : class
    {
        Task<T> GetByIdAsync(int Id);
        Task<IEnumerable<T>> GetAllAsync();

        Task AddAsync (T entity);
        void Update ( T entity);

        void Delete ( T entity);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    }
}
