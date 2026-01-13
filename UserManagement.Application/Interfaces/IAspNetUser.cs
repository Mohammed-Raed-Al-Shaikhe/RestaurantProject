using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces
{
    public interface IAspNetUser
    {
        Task<AspNetUser?> GetByIdAsync(string id);
        Task<IEnumerable<AspNetUser>> GetAllAsync();
        Task Update(AspNetUser user);
        Task Delete(string id);
        Task<IEnumerable<AspNetUser>> FindAsync(Expression<Func<AspNetUser, bool>> predicate);
    }
}
