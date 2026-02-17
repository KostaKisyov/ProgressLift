using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface ITokenService
    {
        public Task<Token?> GenerateTokenAsync(string email, string password , string firstName, string lastName);
    }
}
