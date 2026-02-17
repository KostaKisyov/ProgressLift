using Microsoft.AspNetCore.Identity;
using ProgressLift.API.Controllers;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Domain.Exceptions;

namespace ProgressLift.Domain.Services
{
    public class UsersService : IUserService
    {
        private readonly IUsersRepository _usersRepository;

        public UsersService(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }

        public async Task<int> CreateAsync(User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.PasswordHash))
            {
                throw new ValidationProgressLiftException("User or required fields are null or empty");
            }

            if (user.Email.Length > 30)
            {
                throw new ValidationProgressLiftException("Email length exceeds 30 characters");
            }

            if (user.PasswordHash.Length < 6 || user.PasswordHash.Length > 20)
            {
                throw new ValidationProgressLiftException("Password length must be between 6 and 20 characters");
            }

            var existingUser = await _usersRepository.GetByEmail(user.Email);
            if (existingUser != null)
            {
                throw new ValidationProgressLiftException("Email is already registered.");
            }

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(user, user.PasswordHash);

            var createdUserId = await _usersRepository.RegisterUser(user);

            return createdUserId;
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                throw new ValidationProgressLiftException("Role name cannot be null or empty");
            }

            var users = await _usersRepository.GetUsersByRole(roleName);

            return users;
        }
    }
}
