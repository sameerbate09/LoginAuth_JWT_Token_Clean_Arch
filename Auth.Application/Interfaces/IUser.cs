using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auth.Application.DTOs;

namespace Auth.Application.Interfaces
{
    public interface IUser
    {
        Task<RegisterationResponse> RegisterUserAsync(RegisterUserDTO register);

        Task<LoginResponse> LoginUserAsync(LoginDTO login);
    }
}
