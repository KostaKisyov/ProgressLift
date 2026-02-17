namespace ProgressLift.API.Contracts
{
    public class ExerciseModel
    {
        public int Id { get; set; }

        public string ExerciseName { get; set; }

        public int Sets { get; set; }

        public int Reps { get; set; }

        public decimal Weight { get; set; }

        public int UserId { get; set; }
    }
}
