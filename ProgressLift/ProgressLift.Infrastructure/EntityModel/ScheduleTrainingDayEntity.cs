using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Infrastructure.EntityModel
{
    public class ScheduleTrainingDayEntity
    {
        public int Id { get; set; }

        public string DayName { get; set; }

        public int ScheduleId { get; set; }

        public ScheduleEntity Schedule { get; set; }

        public ICollection<ScheduleTrainingDaysExercisesEntity> ScheduleTrainingDaysExercises { get; set; } = new List<ScheduleTrainingDaysExercisesEntity>();
    }
}
