using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IExerciseService
    {
        Task<Exercise> CreateAsync(Exercise exercise);

        Task<Exercise> UpdateAsync(int id, Exercise exercise);

        Task DeleteAsync(int id);

        Task<Exercise?> GetByIdForUserAsync(int exerciseId, int userId);

        Task<IEnumerable<Exercise>> GetAllByUserIdAsync(int userId);
    }
}
