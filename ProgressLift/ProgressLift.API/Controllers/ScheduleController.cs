using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgressLift.API.Contracts;
using ProgressLift.API.Extensions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Controllers
{

    [ApiController]
    [Authorize(Roles = "Trainee")]
    [Route("[controller]")]

    public class ScheduleController : ControllerBase
    {
        public readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ScheduleModel scheduleModel)
        {
            var userId = User.GetUserId();

            var schedule = scheduleModel.MapToDomain(userId);

            var createdSchedule = await _scheduleService.CreateAsync(schedule);

            return Ok(createdSchedule);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.GetUserId();

            var schedule = await _scheduleService.GetByIdAsync(id, userId);

            return Ok(schedule);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.GetUserId();

            var schedules = await _scheduleService.GetAllByUserIdAsync(userId);

            return Ok(schedules);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _scheduleService.DeleteAsync(id);

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] ScheduleModel scheduleModel)
        {
            var userId = User.GetUserId();

            var schedule = scheduleModel.MapToDomain(userId);

            var updatedSchedule = await _scheduleService.UpdateAsync(schedule);

            return Ok(updatedSchedule);
        }
    }
}
