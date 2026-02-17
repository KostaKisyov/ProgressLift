using Microsoft.AspNetCore.Mvc;
using ProgressLift.API.Contracts;
using ProgressLift.API.Extensions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MealsController : ControllerBase
    {
        private readonly IMealService _mealService;
        public MealsController(IMealService mealService)
        {
            _mealService = mealService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.GetUserId();

            var meal = await _mealService.GetByIdForUserAsync(id, userId);

            return Ok(meal);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.GetUserId();

            var meals = await _mealService.GetAllByUserIdAsync(userId);

            return Ok(meals);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MealModel meal)
        {
            var userId = User.GetUserId();

            var mapMeal = MapToMealExtensions.MapToMeal(meal, userId);

            var createdMeal = await _mealService.CreateAsync(mapMeal);

            return CreatedAtAction(nameof(GetById), new { id = createdMeal.Id }, createdMeal);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MealModel meal)
        {
            var userId = User.GetUserId();

            var updatedMeal = MapToMealExtensions.MapToMeal(meal, userId);

            var result = await _mealService.UpdateAsync(updatedMeal);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mealService.DeleteAsync(id);

            return NoContent();
        }
    }
}
