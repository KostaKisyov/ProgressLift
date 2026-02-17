using System.Security.Claims;

namespace ProgressLift.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            if (user == null)
            {
                throw new UnauthorizedAccessException(nameof(user));
            }

            var userId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (userId == null)
            {
                throw new UnauthorizedAccessException();
            }

            return userId;
        }
    }
}
