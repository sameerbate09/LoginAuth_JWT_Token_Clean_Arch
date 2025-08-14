using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser user;

        public UserController(IUser user)
        {
            this.user = user;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> LogUserIn(LoginDTO login)
        {
            var result = await user.LoginUserAsync(login);
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterationResponse>> RegisterUser(RegisterUserDTO reg)
        {
            var result = await user.RegisterUserAsync(reg);
            return Ok(result);
        }
    }
}
