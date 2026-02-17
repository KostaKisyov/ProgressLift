
using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IMealRepository
    {
        Task<Meal> GetByIdAsync(int id);
        Task<IEnumerable<Meal>> GetAllByUserIdAsync(int userId);
        Task AddAsync(Meal meal);
        Task<Meal> UpdateMealAsync(Meal meal);
        Task DeleteAsync(int id);
    }
}
