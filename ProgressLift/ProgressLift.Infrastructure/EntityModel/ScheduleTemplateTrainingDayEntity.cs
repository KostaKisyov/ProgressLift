namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleTemplateTrainingDayEntity
    {
        public int Id { get; set; }

        public string DayName { get; set; }

        public int ScheduleTemplateId { get; set; }

        public ScheduleTemplateEntity ScheduleTemplate { get; set; }

        public ICollection<ScheduleTemplateTrainingDayExerciseTypeEntity> ScheduleTemplateTrainingDaysExerciseTypes { get; set; } = new List<ScheduleTemplateTrainingDayExerciseTypeEntity>();
    }
}
