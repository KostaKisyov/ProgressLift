namespace ProgressLift.Infrastructure.EntityModel
{
    public class ExerciseEntity
    {
        public int Id { get; set; }

        public string ExerciseName { get; set; }

        public int Sets { get; set; }

        public int Reps { get; set; }

        public decimal Weight { get; set; }

        public int UserId { get; set; }

        public UserEntity User { get; set; }
    }
}