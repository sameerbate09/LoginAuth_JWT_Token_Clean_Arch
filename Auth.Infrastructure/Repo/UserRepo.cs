using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Auth.Application.DTOs;
using Auth.Application.Interfaces;
using Auth.Core.Entities;
using Auth.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Infrastructure.Repo
{
    public class UserRepo : IUser
    {
        private readonly AppDbContext context;
        private readonly IConfiguration configuration;

        public UserRepo(AppDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }
        public async Task<LoginResponse> LoginUserAsync(LoginDTO login)
        {
            var getUser = await context.Users.FirstOrDefaultAsync(x => x.Email == login.Email);
            if (getUser == null)
                return new LoginResponse(false, "Invalid Credentials!");

            bool checkPassword = BCrypt.Net.BCrypt.Verify(login.Password, getUser.Password); 
            if (checkPassword)
                return new LoginResponse(true, "Login Successfully.", GenerateJWTToken(getUser));
            else
                return new LoginResponse(false, "Invalid Credentials!");
        }

        private string GenerateJWTToken(ApplicationUser user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var userClaims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: userClaims,
                expires: DateTime.Now.AddDays(5),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        public async Task<ApplicationUser> FindUserByEmail(string email) =>
            await context.Users.FirstOrDefaultAsync(x=>x.Email == email);

        public async Task<RegisterationResponse> RegisterUserAsync(RegisterUserDTO register)
        {
            var getUser = await FindUserByEmail(register.Email);

            if (getUser != null)
                return new RegisterationResponse(false, "User already exists.");

            await context.Users.AddAsync(new ApplicationUser()
            {
                Name = register.Name,
                Email = register.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(register.Password)
            });

            await context.SaveChangesAsync();
            return new RegisterationResponse(true, "Registered Successfully.");
        }
    }
}
