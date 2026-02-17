namespace ProgressLift.Domain.Models
{
    public class ScheduleTrainingDay
    {
        public int Id { get; set; }

        public string DayName { get; set; }

        public List<Exercise> Exercises{ get; set; } = new();
    }
}
