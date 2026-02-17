using ProgressLift.Domain.Models;

namespace ProgressLift.API.Controllers
{
    public interface IUserService
    {
        public Task<int> CreateAsync(User user);

        public Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName);
    }
}