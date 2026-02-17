using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using System.Data;

namespace ProgressLift.Infrastructure.Data
{
    public class UsersRepository : IUsersRepository
    {
        private readonly ProgressLiftDbContext _context;

        public UsersRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<int> RegisterUser(User user)
        {
            var entity = new UserEntity
            {
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var role in user.Roles)
            {
                entity.UserRoles.Add(new UserRoleEntity
                {
                    RoleId = role.Id
                });
            }

            _context.Users.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task<User?> GetByEmail(string email)
        {
            var entity = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);

            if (entity == null) return null;

            return new User
            {
                Id = entity.Id,
                Email = entity.Email,
                PasswordHash = entity.PasswordHash,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Roles = entity.UserRoles
                    .Select(ur => new Role
                    {
                        Id = ur.Role.Id,
                        Name = ur.Role.Name
                    })
                    .ToList()
            };
        }

        public async Task<IEnumerable<User>> GetUsersByRole(string roleName)
        {
            return await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .AsNoTracking()
                .Where(u => u.UserRoles.Any(ur => ur.Role.Name == roleName))
                .Select(entity => new User
                {
                    Id = entity.Id,
                    Email = entity.Email,
                    PasswordHash = entity.PasswordHash,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    Roles = entity.UserRoles
                        .Select(ur => new Role
                        {
                            Id = ur.Role.Id,
                            Name = ur.Role.Name
                        })
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
