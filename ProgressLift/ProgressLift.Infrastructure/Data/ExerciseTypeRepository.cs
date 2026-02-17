using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Data
{
    public class ExerciseTypeRepository : IExerciseTypeRepository
    {

        private readonly ProgressLiftDbContext _context;

        public ExerciseTypeRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<ExerciseType> Create(ExerciseType exerciseType)
        {
            var entity = new ExerciseTypeEntity
            {
                Name = exerciseType.Name,
                Description = exerciseType.Description,
                MuscleGroup = exerciseType.MuscleGroup,
                DifficultyLevel = exerciseType.DifficultyLevel,
                TrainerId = exerciseType.TrainerId
            };

            _context.ExerciseType.Add(entity);
            await _context.SaveChangesAsync();
            exerciseType.Id = entity.Id;

            return exerciseType;
        }

        public async Task<ExerciseType> GetById(int id)
        {
            var entity = _context.ExerciseType.Find(id);
            var exerciseType = new ExerciseType
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                MuscleGroup = entity.MuscleGroup,
                DifficultyLevel = entity.DifficultyLevel,
                TrainerId = entity.TrainerId,
            };

            return exerciseType;
        }

        public async Task<IEnumerable<ExerciseType>> GetExercisesByUserIdAsync(int trainerId)
        {
            var entities = _context.ExerciseType.Where(e => e.TrainerId == trainerId).ToList();
            var exerciseTypes = new List<ExerciseType>();
            foreach (var entity in entities)
            {
                exerciseTypes.Add(new ExerciseType
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description,
                    MuscleGroup = entity.MuscleGroup,
                    DifficultyLevel = entity.DifficultyLevel,
                    TrainerId = entity.TrainerId
                });
            }
            return exerciseTypes;
        }

        public async Task<ExerciseType> Update(int id ,ExerciseType exerciseType)
        {
            var entity = _context.ExerciseType.Find(id);

            entity.Name = exerciseType.Name;
            entity.Description = exerciseType.Description;
            entity.MuscleGroup = exerciseType.MuscleGroup;
            entity.DifficultyLevel = exerciseType.DifficultyLevel;
            entity.TrainerId = exerciseType.TrainerId;

            _context.ExerciseType.Update(entity);
            _context.SaveChanges();
            return exerciseType;
        }

        public async Task Delete(int id)
        {
            var entity = _context.ExerciseType.Find(id);
            _context.ExerciseType.Remove(entity);
            _context.SaveChanges();
        }
    }
}
