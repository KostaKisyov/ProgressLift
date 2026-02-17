using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Data
{
    public class ExercisesRepository : IExerciseRepository
    {
        private readonly ProgressLiftDbContext _context;

        public ExercisesRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Exercise>> GetAllAsync()
        {
            return await _context.Exercises
                .AsNoTracking()
                .Select(exercies => new Exercise
                {
                    Id = exercies.Id,
                    ExerciseName = exercies.ExerciseName,
                    Sets = exercies.Sets,
                    Reps = exercies.Reps,
                    Weight = exercies.Weight,
                    UserId = exercies.UserId
                })
                .ToListAsync();
        }

        public async Task<Exercise?> GetByIdAsync(int id)
        {
            var exercies = await _context.Exercises.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (exercies == null) return null;

            return new Exercise
            {
                Id = exercies.Id,
                ExerciseName = exercies.ExerciseName,
                Sets = exercies.Sets,
                Reps = exercies.Reps,
                Weight = exercies.Weight,
                UserId = exercies.UserId
            };
        }

        public async Task<Exercise> CreateAsync(Exercise exercies)
        {
            var entity = new ExerciseEntity
            {
                ExerciseName = exercies.ExerciseName,
                Sets = exercies.Sets,
                Reps = exercies.Reps,
                Weight = exercies.Weight,
                UserId = exercies.UserId
            };

            _context.Exercises.Add(entity);
            await _context.SaveChangesAsync();

            exercies.Id = entity.Id;
            return exercies;
        }

        public async Task<Exercise> UpdateAsync(int id, Exercise exercies)
        {
            var entity = await _context.Exercises.FindAsync(id);
            if (entity == null)
            {
                throw new NotFoundProgressLiftException($"Exercise with ID {id} not found.");
            }

            entity.ExerciseName = exercies.ExerciseName;
            entity.Sets = exercies.Sets;
            entity.Reps = exercies.Reps;
            entity.Weight = exercies.Weight;

            await _context.SaveChangesAsync();

            exercies.Id = entity.Id;
            return exercies;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Exercises.FindAsync(id);
            if (entity != null)
            {
                _context.Exercises.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Exercise>> GetExercisesByUserIdAsync(int userId)
        {
            return await _context.Exercises
                .AsNoTracking()
                .Where(exercies => exercies.UserId == userId)
                .Select(exercies => new Exercise
                {
                    Id = exercies.Id,
                    ExerciseName = exercies.ExerciseName,
                    Sets = exercies.Sets,
                    Reps = exercies.Reps,
                    Weight = exercies.Weight,
                    UserId = exercies.UserId
                })
                .ToListAsync();
        }

    }
}
