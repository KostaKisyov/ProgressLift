using Microsoft.AspNetCore.Mvc;
using ProgressLift.Domain.Models;
using ProgressLift.API.Contracts;
using ProgressLift.Domain.Services;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _usersService;
        public UsersController(IUserService usersService)
        {
            _usersService = usersService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationInformationModel register)
        {
            var roles = register.Roles.Select(id => new Role
            {
                Id = id
            }).ToList();

            var createdUser = await _usersService.CreateAsync(new User
            {
                Email = register.Email,
                PasswordHash = register.Password,
                FirstName = register.FirstName,
                LastName = register.LastName,
                Roles =  roles
            });

            return CreatedAtAction(nameof(Register), new { id = createdUser }, createdUser);
        }

        [HttpGet("trainers")]
        public async Task<IActionResult> GetTrainers()
        {
            var trainers = await _usersService.GetUsersByRoleAsync("Trainer");

            return Ok(trainers);
        }
    }
}
