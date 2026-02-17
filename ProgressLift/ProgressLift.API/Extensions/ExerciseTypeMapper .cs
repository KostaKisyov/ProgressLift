using ProgressLift.API.Contracts;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Extensions
{
    public static class MapToExerciseTypeExtensions
    {
        public static ExerciseType MapToDomain(this ExerciseTypeModel exerciseTypeDTO)
        {
            return new ExerciseType
            {
                Id = exerciseTypeDTO.Id,

                Name = exerciseTypeDTO.Name,

                Description = exerciseTypeDTO.Description,

                MuscleGroup = exerciseTypeDTO.MuscleGroup,

                DifficultyLevel = exerciseTypeDTO.DifficultyLevel,

                TrainerId = exerciseTypeDTO.TrainerId
            };
        }
    }
}
