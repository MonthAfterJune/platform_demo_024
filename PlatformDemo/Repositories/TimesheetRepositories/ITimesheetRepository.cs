using ClassLibrary.Models;

namespace PlatformDemo.Repositories.TimesheetRepositories
{
    public interface ITimesheetRepository
    {
        Task<Timesheet> GetAsync(int id);
        Task<IEnumerable<Timesheet>> GetTimesheetsByServicePlanIdAsyn(int id);

    }
}
