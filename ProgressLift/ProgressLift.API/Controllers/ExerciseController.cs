using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgressLift.API.Contracts;
using ProgressLift.API.Extensions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class ExerciseController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExerciseController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.GetUserId();

            var exercises = await _exerciseService.GetAllByUserIdAsync(userId);

            return Ok(exercises);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.GetUserId();

            var exercise = await _exerciseService.GetByIdForUserAsync(id, userId);

            return Ok(exercise);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExerciseModel exercise)
        {
            var userId = User.GetUserId();

            var mapExercise = exercise.MapToDomain();

            var createdExercise = await _exerciseService.CreateAsync(mapExercise);

            return CreatedAtAction(nameof(GetById), new { id = createdExercise.Id }, createdExercise);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExerciseModel exercise)
        {
            var userId = User.GetUserId();

            var existingExercise = await _exerciseService.GetAllByUserIdAsync(userId);

            var mapExerciseToUpdate = exercise.MapToDomain();

            var updatedExercise = await _exerciseService.UpdateAsync(id, mapExerciseToUpdate);

            return Ok(exercise);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.GetUserId();

            var existingExercise = await _exerciseService.GetAllByUserIdAsync(userId);

            await _exerciseService.DeleteAsync(id);

            return NoContent();
        }
    }
}
