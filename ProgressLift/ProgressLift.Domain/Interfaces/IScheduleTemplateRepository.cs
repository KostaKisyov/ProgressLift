using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IScheduleTemplateRepository
    {
        Task<ScheduleTemplate> CreateAsync(ScheduleTemplate scheduleTemplate);

        Task<ScheduleTemplate> UpdateAsync(ScheduleTemplate scheduleTemplate);

        Task DeleteAsync(int id);

        Task<ScheduleTemplate?> GetByIdForUserAsync(int scheduleTemplateId, int userId);

        Task<IEnumerable<ScheduleTemplate>> GetAllByUserIdAsync(int userId);

        Task<ScheduleTemplate?> GetTemplateById(int templateId);
    }
}
