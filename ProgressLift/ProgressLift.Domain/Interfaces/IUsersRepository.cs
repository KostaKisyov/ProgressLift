using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IUsersRepository
    {
        Task<int> RegisterUser(User user);

        Task<User> GetByEmail(string email);

        Task<IEnumerable<User>> GetUsersByRole(string roleName);
    }
}
