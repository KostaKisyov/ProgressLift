using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Mappers
{
    public static class ScheduleTemplateEntityMapper
    {
        public static ScheduleTemplateEntity MapToEntity(this ScheduleTemplate scheduleTemplate)
        {
            return new ScheduleTemplateEntity
            {
                Id = scheduleTemplate.Id,

                Name = scheduleTemplate.Name,

                UserId = scheduleTemplate.UserId,

                ScheduleTemplateTrainingDays = scheduleTemplate.ScheduleTemplateTrainingDays
                    .Select(std => std.MapToEntity())
                    .ToList()
            };
        }

        public static ScheduleTemplateTrainingDayEntity MapToEntity(this ScheduleTemplateTrainingDay scheduleTrainingDay)
        {
            return new ScheduleTemplateTrainingDayEntity
            {
                Id = scheduleTrainingDay.Id,

                DayName = scheduleTrainingDay.DayName,

                ScheduleTemplateTrainingDaysExerciseTypes = scheduleTrainingDay.ExercisesTypes
                    .Select(exType => new ScheduleTemplateTrainingDayExerciseTypeEntity
                    {
                        ExerciseTypeId = exType.Id,
                        ScheduleTemplateTrainingDayId = scheduleTrainingDay.Id
                    })
                    .ToList()
            };
        }
    }
}
