using ProgressLift.Domain.Enums;

namespace ProgressLift.Infrastructure.EntityModel
{
    public class ExerciseTypeEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public MuscleGroupEnum MuscleGroup { get; set; }

        public DifficultyLevelEnum DifficultyLevel { get; set; }

        public int TrainerId { get; set; }

        public UserEntity Trainer { get; set; }
    }
}
