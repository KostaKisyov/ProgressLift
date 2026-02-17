using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IExerciseTypeService
    {
        public Task<ExerciseType> CreateAsync(ExerciseType exerciseType);

        public Task<ExerciseType> GetByIdAsync(int id);

        public Task<ExerciseType> UpdateAsync(int id, ExerciseType exerciseType);

        public Task DeleteAsync(int id);

        Task<IEnumerable<ExerciseType>> GetAllByUserIdAsync(int trainerId);
    }
}
