namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleTemplateTrainingDayExerciseTypeEntity
    {
        public int ScheduleTemplateTrainingDayId { get; set; }

        public ScheduleTemplateTrainingDayEntity ScheduleTemplateTrainingDay { get; set; }

        public int ExerciseTypeId { get; set; }

        public ExerciseTypeEntity ExerciseType { get; set; }
    }
}