using ProgressLift.Domain.Models;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;

namespace ProgressLift.API.Services
{
    public class ExercisesService : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepository;

        public ExercisesService(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task<Exercise> CreateAsync(Exercise exercise) => await _exerciseRepository.CreateAsync(exercise).ConfigureAwait(false);

        public async Task<Exercise> UpdateAsync(int id, Exercise exercise) => await _exerciseRepository.UpdateAsync(id, exercise);

        public async Task DeleteAsync(int id) => await _exerciseRepository.DeleteAsync(id);

        public async Task<Exercise> GetByIdForUserAsync(int exerciseId, int userId)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(exerciseId);

            return exercise;
        }
        public async Task<IEnumerable<Exercise>> GetAllByUserIdAsync(int userId)
        {
            var exercises = await _exerciseRepository.GetExercisesByUserIdAsync(userId);
            return exercises;
        }
    }
}
