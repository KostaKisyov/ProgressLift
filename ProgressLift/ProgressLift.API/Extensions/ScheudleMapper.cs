using ProgressLift.API.Contracts;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Extensions
{
    public static class ScheudleMapper
    {
        public static Schedule MapToDomain(this ScheduleModel scheduleTemplateDTO, int userId)
        {
            return new Schedule
            {
                Id = scheduleTemplateDTO.Id,

                Name = scheduleTemplateDTO.Name,

                UserId = userId,

                ScheduleTrainingDays = scheduleTemplateDTO.ScheduleTrainingDays
                    .Select(std => std.MapToDomain())
                    .ToList()
            };
        }

        public static ScheduleTrainingDay MapToDomain(this ScheduleTrainingDayModel scheduleTrainingDayModel)
        {
            return new ScheduleTrainingDay
            {
                Id = scheduleTrainingDayModel.Id,

                DayName = scheduleTrainingDayModel.DayName,

                Exercises = scheduleTrainingDayModel.Exercises
                    .Select(e => e.MapToDomain())
                    .ToList()
            };
        }
    }
}
