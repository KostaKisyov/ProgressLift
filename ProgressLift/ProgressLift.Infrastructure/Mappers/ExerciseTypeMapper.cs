using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
namespace ProgressLift.Infrastructure.Mappers
{
    public static class ExerciseTypeMapper
    {
        public static ExerciseType MapToDomain(this ExerciseTypeEntity exerciseType)
        {
            return new ExerciseType
            {
                Id = exerciseType.Id,

                Name = exerciseType.Name,

                Description = exerciseType.Description,

                MuscleGroup = exerciseType.MuscleGroup,

                DifficultyLevel = exerciseType.DifficultyLevel,

                TrainerId = exerciseType.TrainerId
            };
        }
    }
}
 