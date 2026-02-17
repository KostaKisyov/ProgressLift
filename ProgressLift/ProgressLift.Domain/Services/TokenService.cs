using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProgressLift.Domain.Services
{
    public class TokenService : ITokenService
    {
        private readonly IUsersRepository _userRepository;
        private readonly IConfiguration _configuration;

        public TokenService(IUsersRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<Token?> GenerateTokenAsync(string email, string password, string firstName, string lastName)
        {
            var dbUser = await _userRepository.GetByEmail(email);
            if (dbUser is null)
            {
                throw new ValidationProgressLiftException("Invalid email or password");
            }

            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(dbUser, dbUser.PasswordHash, password);
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                throw new ValidationProgressLiftException("Invalid email or password");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, dbUser.Id.ToString()),
                new Claim(ClaimTypes.Name, dbUser.Email),
                new Claim(ClaimTypes.GivenName, dbUser.FirstName),
                new Claim(ClaimTypes.Surname, dbUser.LastName),
            };

            foreach (var role in dbUser.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }

            var jwtSettings = _configuration.GetSection("Jwt");
            var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"]!);
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: signinCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return new Token
            {
                Access = tokenString,
                FirstName = dbUser.FirstName,
                LastName = dbUser.LastName,
                Roles = dbUser.Roles,
            };
        }
    }
}
