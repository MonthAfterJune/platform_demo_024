using ClassLibrary.Models;
using PlatformDemo.Repositories.TimesheetRepositories;

namespace PlatformDemo.Services.TimesheetServices
{
    public class TimesheetService : ITimesheetService
    {
        private readonly ITimesheetRepository _timesheetRepository;
        public TimesheetService(ITimesheetRepository timesheetRepository)
        {
            _timesheetRepository = timesheetRepository;
        }

        public Task<Timesheet> GetAsync(int id)
        {
            return _timesheetRepository.GetAsync(id);
        }

        public Task<IEnumerable<Timesheet>> GetTimesheetsByServicePlanIdAsync(int id)
        {
            return _timesheetRepository.GetTimesheetsByServicePlanIdAsyn(id);
        }
    }
}
