namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        public UserEntity User { get; set; }

        public ICollection<ScheduleTrainingDayEntity> ScheduleTrainingDays { get; set; } = new List<ScheduleTrainingDayEntity>();
    }
}
