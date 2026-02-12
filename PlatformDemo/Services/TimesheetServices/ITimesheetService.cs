using ClassLibrary.Models;

namespace PlatformDemo.Services.TimesheetServices
{
    public interface ITimesheetService
    {
        Task<Timesheet> GetAsync(int id);
        Task<IEnumerable<Timesheet>> GetTimesheetsByServicePlanIdAsync(int id);
    }
}
