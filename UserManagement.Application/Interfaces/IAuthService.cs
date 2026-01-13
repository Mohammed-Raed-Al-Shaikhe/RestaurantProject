using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.DTOs;

namespace UserManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(UserRegisterDto request);
        Task<string> Login(UserLoginDto request);

    }
}
