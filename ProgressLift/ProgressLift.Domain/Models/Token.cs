namespace ProgressLift.Domain.Models
{
    public class Token
    {
        public string? Access { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public List<Role> Roles { get; set; }
    }
}
