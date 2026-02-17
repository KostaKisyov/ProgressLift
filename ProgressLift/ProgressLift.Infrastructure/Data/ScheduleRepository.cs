using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using ProgressLift.Infrastructure.Mappers;

namespace ProgressLift.Infrastructure.Data
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly ProgressLiftDbContext _context;

        public ScheduleRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<Schedule> CreateAsync(Schedule schedule)
        {
            var entity = schedule.MapToEntity();

            _context.Schedules.Add(entity);

            await _context.SaveChangesAsync();

            schedule.Id = entity.Id;

            return schedule;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Schedules.FirstOrDefaultAsync(e => e.Id == id);
            if (entity != null)
            {
                _context.Schedules.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Schedule?> GetByIdAsync(int scheduleId, int userId)
        {
            var entities = await _context.Schedules
                .Include(s => s.ScheduleTrainingDays)
                    .ThenInclude(std => std.ScheduleTrainingDaysExercises)
                        .ThenInclude(stde => stde.Exercise)
                .FirstOrDefaultAsync(s => s.Id == scheduleId && s.UserId == userId);

            return entities.MapToDomain();
        }

        public async Task<IEnumerable<Schedule>> GetAllByUserIdAsync(int userId)
        {
            var entities = await _context.Schedules
                .Include(s => s.ScheduleTrainingDays)
                    .ThenInclude(std => std.ScheduleTrainingDaysExercises)
                        .ThenInclude(stde => stde.Exercise)
                .Where(s => s.UserId == userId)
                .ToListAsync();

            return entities.Select(e => e.MapToDomain());
        }

        public async Task<Schedule> UpdateAsync(Schedule schedule)
        {
            var entity = await _context.Schedules
                .Include(s => s.ScheduleTrainingDays)
                    .ThenInclude(std => std.ScheduleTrainingDaysExercises)
                .FirstOrDefaultAsync(s => s.Id == schedule.Id && s.UserId == schedule.UserId);

            entity.Id = schedule.Id;

            entity.Name = schedule.Name;

            entity.UserId = schedule.UserId;

           var updated = entity.ScheduleTrainingDays = schedule.ScheduleTrainingDays
                .Select(std => std.MapToEntity())
                .ToList();

            entity.ScheduleTrainingDays = updated;

            _context.Schedules.Update(entity);

            await _context.SaveChangesAsync();

            return schedule;
        }
    }
}
