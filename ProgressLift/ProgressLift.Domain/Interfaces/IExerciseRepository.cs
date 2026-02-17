using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IExerciseRepository
    {
        public Task<IEnumerable<Exercise>> GetAllAsync();

        public Task<Exercise> GetByIdAsync(int id);

        public Task<Exercise> CreateAsync(Exercise exercise);

        public Task<Exercise> UpdateAsync(int id, Exercise exercise);

        Task DeleteAsync(int id);

        Task<IEnumerable<Exercise>> GetExercisesByUserIdAsync(int userId);
    }
}
