using ProgressLift.API.Contracts;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Extensions
{
    public static class MapToExerciseExtensions
    {
        public static Exercise MapToDomain(this ExerciseModel exercise)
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
