using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Mappers
{
    public static class ScheduleTemplateMapper
    {
        public static List<ScheduleTemplate> MapToDomain(this List<ScheduleTemplateEntity> scheduleTemplateEntity)
        {
            return scheduleTemplateEntity.Select(st => new ScheduleTemplate
            {
                Id = st.Id,

                Name = st.Name,

                UserId = st.UserId,

                ScheduleTemplateTrainingDays = st.ScheduleTemplateTrainingDays
                    .Select(std => std.MapToDomain())
                    .ToList()

            }).ToList();
        }

        public static ScheduleTemplate MapToDomain(this ScheduleTemplateEntity st)
        {
            return new ScheduleTemplate
            {
                Id = st.Id,
                Name = st.Name,
                UserId = st.UserId,
                ScheduleTemplateTrainingDays = st.ScheduleTemplateTrainingDays
                    .Select(std => std.MapToDomain())
                    .ToList()
            };
        }

        public static ScheduleTemplateTrainingDay MapToDomain(this ScheduleTemplateTrainingDayEntity scheduleTrainingDayEntity)
        {
            return new ScheduleTemplateTrainingDay
            {
                Id = scheduleTrainingDayEntity.Id,

                DayName = scheduleTrainingDayEntity.DayName,

                ExercisesTypes = scheduleTrainingDayEntity.ScheduleTemplateTrainingDaysExerciseTypes
                    .Select(exEntity => exEntity.ExerciseType.MapToDomain())
                    .ToList()
            };
        }
    }
}
