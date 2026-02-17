using ProgressLift.API.Contracts;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Extensions
{
    public static class ScheduleTemplateMappper
    {
        public static ScheduleTemplate MapToDomain(this ScheduleTemplateModel scheduleTemplateModel, int userId)
        {
            return new ScheduleTemplate
            {
                Id = scheduleTemplateModel.Id,

                Name = scheduleTemplateModel.Name,

                UserId = userId,

                ScheduleTemplateTrainingDays = scheduleTemplateModel.scheduleTemplateTrainingDays
                    .Select(std => std.MapToDomain())
                    .ToList()
            };
        }

        public static ScheduleTemplateTrainingDay MapToDomain(this ScheduleTemplateTrainingDayModel scheduleTrainingDayModel)
        {
            return new ScheduleTemplateTrainingDay
            {
                Id = scheduleTrainingDayModel.Id,

                DayName = scheduleTrainingDayModel.DayName,

                ExercisesTypes = scheduleTrainingDayModel.ExercisesTypes
                    .Select(exModel => exModel.MapToDomain()).ToList()
            };
        }
    }
}
