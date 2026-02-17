using ProgressLift.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ProgressLift.API.Contracts
{
    public class ExerciseTypeModel
    {
        public int Id { get; set; }

        [Required]
        [MinLength(2)]
        public string Name { get; set; }

        public string Description { get; set; }

        public MuscleGroupEnum MuscleGroup { get; set; }

        public DifficultyLevelEnum DifficultyLevel { get; set; }

        public int TrainerId { get; set; }
    }
}
