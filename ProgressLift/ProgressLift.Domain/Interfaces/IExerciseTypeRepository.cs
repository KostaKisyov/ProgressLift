using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IExerciseTypeRepository
    {
        public Task<ExerciseType> Create(ExerciseType exerciseType);

        public Task<ExerciseType> GetById(int id);

        public Task<ExerciseType> Update(int id, ExerciseType exerciseType);

        public Task Delete(int id);

        public Task<IEnumerable<ExerciseType>> GetExercisesByUserIdAsync(int trainerId);
    }
}

