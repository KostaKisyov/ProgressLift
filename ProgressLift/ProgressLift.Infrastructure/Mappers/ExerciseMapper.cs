using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Mappers
{
    public static class ExerciseMapper
    {
        public static Exercise MapToDomain(this ExerciseEntity exercise)
        {
            return new Exercise
            {
                Id = exercise.Id,
                ExerciseName = exercise.ExerciseName,
                Sets = exercise.Sets,
                Reps = exercise.Reps,
                Weight = exercise.Weight,
                UserId = exercise.UserId
            };
        }
    }
}
