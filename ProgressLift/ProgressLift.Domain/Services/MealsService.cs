using ProgressLift.Domain.Models;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.Domain.Services
{
    public class MealsService : IMealService
    {
        private readonly IMealRepository _mealRepository;
        public MealsService(IMealRepository mealRepository)
        {
            _mealRepository = mealRepository;
        }

        public async Task<Meal> CreateAsync(Meal meal)
        {
            await _mealRepository.AddAsync(meal);
            var createdMeal = await _mealRepository.GetByIdAsync(meal.Id);
            return createdMeal;
        }

        public async Task DeleteAsync(int id)
        {
            var existingMeal = await _mealRepository.GetByIdAsync(id);
            if (existingMeal == null)
            {
                throw new NotFoundProgressLiftException($"Meal with ID {id} not found.");
            }
            await _mealRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Meal>> GetAllByUserIdAsync(int userId)
        {
            return await _mealRepository.GetAllByUserIdAsync(userId);
        }

        public async Task<Meal?> GetByIdForUserAsync(int mealId, int userId)
        {
            var meal = await _mealRepository.GetByIdAsync(mealId);
            if (meal == null)
            {
                throw new NotFoundProgressLiftException($"Meal with ID {mealId} not found.");
            }

            if (meal.UserId != userId)
            {
                throw new ProgressLiftException($"Meal with ID {mealId} does not belong to user {userId}.");
            }
            return meal;
        }

        public async Task<Meal> UpdateAsync(Meal meal)
        {
            return await _mealRepository.UpdateMealAsync(meal);
        }
    }
}
