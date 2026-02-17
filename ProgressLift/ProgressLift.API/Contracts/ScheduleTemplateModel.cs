using System.Text.Json.Serialization;

namespace ProgressLift.API.Contracts
{
    public class ScheduleTemplateModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int UserId { get; set; }

        [JsonPropertyName("scheduleTemplateTrainingDays")]
        public List<ScheduleTemplateTrainingDayModel> scheduleTemplateTrainingDays { get; set; } = new();
    }
}
