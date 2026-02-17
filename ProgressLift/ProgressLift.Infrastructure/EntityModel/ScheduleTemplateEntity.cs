namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleTemplateEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        public UserEntity User { get; set; }

        public ICollection<ScheduleTemplateTrainingDayEntity> ScheduleTemplateTrainingDays { get; set; } = new List<ScheduleTemplateTrainingDayEntity>();
    }
}
