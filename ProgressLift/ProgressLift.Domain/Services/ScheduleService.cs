using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Services
{
    public class ScheduleService : IScheduleService
    {
        public readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public Task<Schedule> CreateAsync(Schedule schedule) => _scheduleRepository.CreateAsync(schedule);

        public Task DeleteAsync(int id) => _scheduleRepository.DeleteAsync(id);

        public Task<Schedule> GetByIdAsync(int scheduleId, int id) => _scheduleRepository.GetByIdAsync(scheduleId,id);

        public Task<IEnumerable<Schedule>> GetAllByUserIdAsync(int userId) => _scheduleRepository.GetAllByUserIdAsync(userId);

        public Task<Schedule> UpdateAsync(Schedule schedule) => _scheduleRepository.UpdateAsync(schedule);
    }
}
