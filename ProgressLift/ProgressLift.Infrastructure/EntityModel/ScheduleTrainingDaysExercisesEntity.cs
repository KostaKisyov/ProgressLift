namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleTrainingDaysExercisesEntity
    {
        public int ScheduleTrainingDayId { get; set; }

        public ScheduleTrainingDayEntity ScheduleTrainingDay { get; set; }

        public int ExerciseId { get; set; }

        public ExerciseEntity Exercise { get; set; }
    }
}
