using Microsoft.AspNetCore.Mvc;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRolesService _rolesService;
        public RolesController(IRolesService rolesService)
        {
            _rolesService = rolesService;
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _rolesService.GetAll();
            return Ok(roles);
        }
    }
}
