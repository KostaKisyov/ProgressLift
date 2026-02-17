namespace ProgressLift.API.Contracts
{
    public class ScheduleTemplateTrainingDayModel
    {
        public int Id { get; set; }
        public string DayName { get; set; }
        public List<ExerciseTypeModel> ExercisesTypes { get; set; } = new();
    }
}