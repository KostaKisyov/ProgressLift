namespace ProgressLift.Domain.Models
{
    public class ScheduleTemplate
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        public List<ScheduleTemplateTrainingDay> ScheduleTemplateTrainingDays { get; set; } = new List<ScheduleTemplateTrainingDay>();
    }
}
