using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Services
{
    public class ExerciseTypeService : IExerciseTypeService
    {
        public readonly IExerciseTypeRepository _exerciseTypeRepository;

        public ExerciseTypeService(IExerciseTypeRepository exerciseTypeRepository)
        {
            _exerciseTypeRepository = exerciseTypeRepository;
        }

        public async Task<ExerciseType> CreateAsync(ExerciseType exerciseType) => await _exerciseTypeRepository.Create(exerciseType);
        
        public async Task<ExerciseType> GetByIdAsync(int id) => await _exerciseTypeRepository.GetById(id);
        
        public async Task<ExerciseType> UpdateAsync(int id ,ExerciseType exerciseType) => await _exerciseTypeRepository.Update(id, exerciseType);
        
        public async Task<IEnumerable<ExerciseType>> GetAllByUserIdAsync(int trainerId)
        {
            var exercises = await _exerciseTypeRepository.GetExercisesByUserIdAsync(trainerId);
            return exercises;
        }

        public async Task DeleteAsync(int id) => await _exerciseTypeRepository.Delete(id);
    }
}
