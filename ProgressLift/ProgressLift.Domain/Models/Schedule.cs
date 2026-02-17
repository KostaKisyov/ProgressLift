namespace ProgressLift.Domain.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        public List<ScheduleTrainingDay> ScheduleTrainingDays { get; set; } = new List<ScheduleTrainingDay>();
    }
}
