using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Services
{
    public class AspNetUserService : IAspNetUser
    {
        private readonly IRepository<AspNetUser> _repository;

        public AspNetUserService(IRepository<AspNetUser> repository)
        {
            _repository = repository;
        }

        public async Task Delete(string id)
        {
           await _repository.Delete(id);
        }

        public async Task<IEnumerable<AspNetUser>> FindAsync(Expression<Func<AspNetUser, bool>> predicate)
        {
            return await _repository.FindAsync(predicate);
        }

        public async Task<IEnumerable<AspNetUser>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<AspNetUser?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task Update(AspNetUser user)
        {
             await _repository.Update(user);
        }

    }
}
