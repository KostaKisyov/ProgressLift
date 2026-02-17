using ProgressLift.Domain.Models;

namespace ProgressLift.API.Contracts
{
    public class RegistrationInformationModel
    {
        public string Email { get; set; }

        public string Password{ get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public List<int> Roles { get; set; } = new List<int>();
    }
}
