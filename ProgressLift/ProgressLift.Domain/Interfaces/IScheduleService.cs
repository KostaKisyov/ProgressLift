using ProgressLift.Domain.Models;
namespace ProgressLift.Domain.Interfaces
{
    public interface IScheduleService
    {
        Task<Schedule> CreateAsync(Schedule schedule);

        Task DeleteAsync(int id);

        Task<Schedule> GetByIdAsync(int scheduleId, int id);

        Task<IEnumerable<Schedule>> GetAllByUserIdAsync(int userId);

        Task<Schedule> UpdateAsync(Schedule schedule);
    }
}
