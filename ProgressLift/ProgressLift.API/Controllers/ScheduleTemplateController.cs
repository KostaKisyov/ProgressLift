using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgressLift.API.Contracts;
using ProgressLift.API.Extensions;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ScheduleTemplateController : ControllerBase
    {
        private readonly IScheduleTemplateService _scheduleTemplateService;

        public ScheduleTemplateController(IScheduleTemplateService scheduleTemplateService)
        {
            _scheduleTemplateService = scheduleTemplateService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.GetUserId();

            var template = await _scheduleTemplateService.GetByIdForUserAsync(id, userId);

            return Ok(template);
        }

        [HttpGet("all/user/{userId}")]
        public async Task<IActionResult> GetAllTemplatesByUserId(int userId)
        {
            var templates = await _scheduleTemplateService.GetAllByUserIdAsync(userId);

            return Ok(templates);
        }

        [HttpGet("{templateId}/template")]
        public async Task<IActionResult> GetTemplateById(int templateId)
        {
            var userId = User.GetUserId();

            var template = await _scheduleTemplateService.GetTemplateById(templateId);
           
            return Ok(template);
        }

        [HttpPost]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Create([FromBody] ScheduleTemplateModel model)
        {
            var userId = User.GetUserId();

            var template = model.MapToDomain(userId);

            var created = await _scheduleTemplateService.CreateAsync(template);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Update([FromBody] ScheduleTemplateModel model)
        {
            var userId = User.GetUserId();

            var template = model.MapToDomain(userId);

            var updated = await _scheduleTemplateService.UpdateAsync(template);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Delete(int id)
        {
            await _scheduleTemplateService.DeleteAsync(id);

            return NoContent();
        }
    }
}
