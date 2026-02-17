using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Data
{
    public class RolesRepository: IRolesRepository
    {
        private readonly ProgressLiftDbContext _context;

        public RolesRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<Role> GetById(int Id)
        {
            var entity = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == Id);

            if (entity == null)
            {
                return null;
            }

            var role = new Role
            {
                Id = entity.Id,
                Name = entity.Name
            };

            return role;
        }

        public async Task<List<Role>> GetAll()
        {
            var entities = await _context.Roles
                .AsNoTracking()
                .ToListAsync();

            var roles = entities.Select(e => new Role
            {
                Id = e.Id,
                Name = e.Name
            }).ToList();

            return roles;
        }
    }
}
