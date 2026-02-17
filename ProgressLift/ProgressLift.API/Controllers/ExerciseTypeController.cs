using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgressLift.API.Contracts;
using ProgressLift.API.Extensions;
using ProgressLift.API.Services;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Trainer")]
    [Route("[controller]")]
    public class ExerciseTypeController : ControllerBase
    {
        private readonly IExerciseTypeService _exerciseTypeService;

        public ExerciseTypeController(IExerciseTypeService exerciseTypeService)
        {
            _exerciseTypeService = exerciseTypeService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExerciseTypeModel exerciseType)
        {
            var updatedExerciseType = MapToExerciseTypeExtensions.MapToDomain(exerciseType);

            var created = await _exerciseTypeService.CreateAsync(updatedExerciseType);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var exerciseType = await _exerciseTypeService.GetByIdAsync(id);

            return Ok(exerciseType);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var trainerId = User.GetUserId();
            var exerciseTypes = await _exerciseTypeService.GetAllByUserIdAsync(trainerId);
            return Ok(exerciseTypes);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExerciseTypeModel exerciseType)
        {
            var mapedExerciseType = MapToExerciseTypeExtensions.MapToDomain(exerciseType);

            var updated = await _exerciseTypeService.UpdateAsync(id, mapedExerciseType);

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _exerciseTypeService.DeleteAsync(id);

            return NoContent();
        }
    }
}
