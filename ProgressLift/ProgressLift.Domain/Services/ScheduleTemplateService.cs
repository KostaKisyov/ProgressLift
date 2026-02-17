using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;

namespace ProgressLift.Domain.Services
{
    public class ScheduleTemplateService : IScheduleTemplateService
    {
        private readonly IScheduleTemplateRepository _scheduleTemplateRepository;

        public ScheduleTemplateService(IScheduleTemplateRepository scheduleTemplateRepository)
        {
            _scheduleTemplateRepository = scheduleTemplateRepository;
        }

        public async Task<ScheduleTemplate> CreateAsync(ScheduleTemplate scheduleTemplate)
            => await _scheduleTemplateRepository.CreateAsync(scheduleTemplate); 

        public async Task DeleteAsync(int id) => await _scheduleTemplateRepository.DeleteAsync(id);

        public async Task<IEnumerable<ScheduleTemplate>> GetAllByUserIdAsync(int userId) 
            => await _scheduleTemplateRepository.GetAllByUserIdAsync(userId);

        public async Task<ScheduleTemplate> GetTemplateById(int templateId)
        {
            var scheduleTemplate = await _scheduleTemplateRepository.GetTemplateById(templateId); 
            if (scheduleTemplate == null)
            {
                throw new NotFoundProgressLiftException("Schedule template not found.");
            }

            return scheduleTemplate;
        }
        public async Task<ScheduleTemplate?> GetByIdForUserAsync(int scheduleTemplateId, int userId)
        {
            var scheduleTemplate = await _scheduleTemplateRepository.GetByIdForUserAsync(scheduleTemplateId, userId);

            if (scheduleTemplate == null)
            {
                throw new NotFoundProgressLiftException("Schedule template not found.");
            }

            return scheduleTemplate;
        }

        public async Task<ScheduleTemplate> UpdateAsync(ScheduleTemplate scheduleTemplate)
            =>  await _scheduleTemplateRepository.UpdateAsync(scheduleTemplate);
    }
}
