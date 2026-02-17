namespace ProgressLift.API.Contracts
{
    public class ScheduleTrainingDayModel
    {
        public int Id { get; set; }

        public string DayName { get; set; }

        public List<ExerciseModel> Exercises { get; set; } = new();
    }
}
