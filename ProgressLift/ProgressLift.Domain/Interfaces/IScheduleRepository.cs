using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Interfaces
{
    public interface IScheduleRepository
    {
        Task<Schedule> CreateAsync(Schedule schedule);

        Task<Schedule> GetByIdAsync(int scheduleId, int id);

        Task<IEnumerable<Schedule>> GetAllByUserIdAsync(int userId);

        Task DeleteAsync(int id);

        Task<Schedule> UpdateAsync(Schedule schedule);
    }
}
