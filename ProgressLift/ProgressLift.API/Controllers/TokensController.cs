using Microsoft.AspNetCore.Mvc;
using ProgressLift.Domain.Models;
using ProgressLift.Domain.Interfaces;


namespace ProgressLift.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TokensController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public TokensController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] TokenRequest user)
        {
            var token = await _tokenService.GenerateTokenAsync(user.Email, user.Password, user.FirstName, user.LastName);

            if (token is null)
            {
                return Unauthorized();
            }

            return Ok(token);
        }
    }
}
