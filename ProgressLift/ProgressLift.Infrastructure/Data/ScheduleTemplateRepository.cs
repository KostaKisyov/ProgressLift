using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using ProgressLift.Infrastructure.Mappers;

namespace ProgressLift.Infrastructure.Data
{
    public class ScheduleTemplateRepository : IScheduleTemplateRepository
    {
        private readonly ProgressLiftDbContext _context;

        public ScheduleTemplateRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<ScheduleTemplate> CreateAsync(ScheduleTemplate scheduleTemplate)
        {
            var entity = scheduleTemplate.MapToEntity();

            _context.ScheduleTemplates.Add(entity);

            await _context.SaveChangesAsync();

            scheduleTemplate.Id = entity.Id;

            return scheduleTemplate;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.ScheduleTemplates.FirstOrDefaultAsync(e => e.Id == id);

            if (entity != null)
            {
                _context.ScheduleTemplates.Remove(entity);

                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ScheduleTemplate>> GetAllByUserIdAsync(int userId)
        {
            var entities = await _context.ScheduleTemplates
                .Include(st => st.ScheduleTemplateTrainingDays)
                    .ThenInclude(std => std.ScheduleTemplateTrainingDaysExerciseTypes)
                        .ThenInclude(stdet => stdet.ExerciseType)
                .Where(e => e.UserId == userId)
                .ToListAsync();

            return entities.MapToDomain();
        }

        public async Task<ScheduleTemplate?> GetByIdForUserAsync(int scheduleTemplateId, int userId)
        {
            var entities = await _context.ScheduleTemplates
                 .Include(st => st.ScheduleTemplateTrainingDays)
                 .ThenInclude(std => std.ScheduleTemplateTrainingDaysExerciseTypes)
                 .ThenInclude(e => e.ExerciseType)
                 .FirstOrDefaultAsync(e => e.Id == scheduleTemplateId && e.UserId == userId);

            if (entities == null)
            {
                return null;
            }

            return entities.MapToDomain();
        }

        public async Task<ScheduleTemplate?> GetTemplateById(int templateId)
        {
            var entity = await _context.ScheduleTemplates
                .Include(st => st.ScheduleTemplateTrainingDays)
                .ThenInclude(std => std.ScheduleTemplateTrainingDaysExerciseTypes)
                .ThenInclude(e => e.ExerciseType)
                .FirstOrDefaultAsync(e => e.Id == templateId);
            if (entity == null)
            {
                return null;
            }
            return entity.MapToDomain();
        }

        public async Task<ScheduleTemplate> UpdateAsync(ScheduleTemplate scheduleTemplate)
        {
            var entity = _context.ScheduleTemplates
                .Include(st => st.ScheduleTemplateTrainingDays)
                .ThenInclude(std => std.ScheduleTemplateTrainingDaysExerciseTypes)
                .FirstOrDefault(e => e.Id == scheduleTemplate.Id);

            entity.Id = scheduleTemplate.Id;

            entity.Name = scheduleTemplate.Name;

            entity.UserId = scheduleTemplate.UserId;

            var updatedTrainingDays = scheduleTemplate.ScheduleTemplateTrainingDays.Select(std => std.MapToEntity()).ToList();

            entity.ScheduleTemplateTrainingDays = updatedTrainingDays;

            _context.ScheduleTemplates.Update(entity);

            await _context.SaveChangesAsync();

            return scheduleTemplate;
        }
    }
}
