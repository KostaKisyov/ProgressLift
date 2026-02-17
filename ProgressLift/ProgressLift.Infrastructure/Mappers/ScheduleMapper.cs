using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;

namespace ProgressLift.Infrastructure.Mappers
{
    public static class ScheduleMapper
    {
        public static List<Schedule> MapToDomain(this List<ScheduleEntity> scheduleEntity)
        {
            return scheduleEntity.Select(schedule => new Schedule
            {
                Id = schedule.Id,

                Name = schedule.Name,

                UserId = schedule.UserId,

                ScheduleTrainingDays = schedule.ScheduleTrainingDays
                    .Select(day => day.MapToDomain())
                    .ToList()

            }).ToList();
        }

        public static Schedule MapToDomain(this ScheduleEntity scheduleEntity)
        {
            return new Schedule
            {
                Id = scheduleEntity.Id,
                Name = scheduleEntity.Name,
                UserId = scheduleEntity.UserId,
                ScheduleTrainingDays = scheduleEntity.ScheduleTrainingDays
                    .Select(day => day.MapToDomain())
                    .ToList()
            };
        }

        public static ScheduleTrainingDay MapToDomain(this ScheduleTrainingDayEntity scheduleTrainingDay)
        {
            return new ScheduleTrainingDay
            {
                Id = scheduleTrainingDay.Id,

                DayName = scheduleTrainingDay.DayName,

                Exercises = scheduleTrainingDay.ScheduleTrainingDaysExercises
                    .Select(exercise => exercise.Exercise.MapToDomain())
                    .ToList()   
            };
        }
        public static List<ScheduleTrainingDay> MapToDomain(this List<ScheduleTrainingDayEntity> scheduleTrainingDay)
        {
            return scheduleTrainingDay.Select(day => new ScheduleTrainingDay
            {
                Id = day.Id,

                DayName = day.DayName,

                Exercises = day.ScheduleTrainingDaysExercises
                    .Select(exercise => exercise.Exercise.MapToDomain())
                    .ToList()
            }).ToList();
        }
    }
}
