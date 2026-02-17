namespace ProgressLift.Domain.Models
{
    public class ScheduleTemplateTrainingDay
    {
        public int Id { get; set; }

        public string DayName { get; set; }

        public List<ExerciseType> ExercisesTypes { get; set; } = new();
    }
}
