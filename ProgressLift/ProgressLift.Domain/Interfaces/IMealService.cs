using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IMealService
    {
        Task<Meal> CreateAsync(Meal meal);
        Task<Meal> UpdateAsync(Meal meal);
        Task DeleteAsync(int id);
        Task<Meal?> GetByIdForUserAsync(int mealId, int userId);
        Task<IEnumerable<Meal>> GetAllByUserIdAsync(int userId);
    }
}
