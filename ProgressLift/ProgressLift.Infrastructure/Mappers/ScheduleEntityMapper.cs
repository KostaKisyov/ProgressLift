using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Infrastructure.Mappers
{
    public static class ScheduleEntityMapper
    {
        public static ScheduleEntity MapToEntity(this Schedule schedule)
        {
            return new ScheduleEntity
            {
                Id = schedule.Id,
                Name = schedule.Name,
                UserId = schedule.UserId,
                ScheduleTrainingDays = schedule.ScheduleTrainingDays
                    .Select(std => std.MapToEntity())
                    .ToList()
            };
        }

        public static ScheduleTrainingDayEntity MapToEntity(this ScheduleTrainingDay scheduleTrainingDay)
        {
            return new ScheduleTrainingDayEntity
            {
                Id = scheduleTrainingDay.Id,
                DayName = scheduleTrainingDay.DayName,
                ScheduleTrainingDaysExercises =  scheduleTrainingDay.Exercises
                    .Select(ex => new ScheduleTrainingDaysExercisesEntity
                    {
                        ExerciseId = ex.Id,
                        ScheduleTrainingDayId = scheduleTrainingDay.Id
                    })
                    .ToList(),
            };
        }
    }
}
