using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(object id);
        Task<IEnumerable<T>> GetAllAsync();
        Task Update(T entity);
        Task Delete(object id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    }

}
