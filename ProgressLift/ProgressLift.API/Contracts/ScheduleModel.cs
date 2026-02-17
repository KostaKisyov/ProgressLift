namespace ProgressLift.API.Contracts
{
    public class ScheduleModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        public List<ScheduleTrainingDayModel> ScheduleTrainingDays { get; set; } = new();
    }
}
