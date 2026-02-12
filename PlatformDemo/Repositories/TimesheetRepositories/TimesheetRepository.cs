using ClassLibrary.DataContext;
using ClassLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace PlatformDemo.Repositories.TimesheetRepositories
{
    public class TimesheetRepository : ITimesheetRepository
    {
        private readonly AppDbContext _context;
        public TimesheetRepository(AppDbContext context)
        {
            _context = context;
            
        }

        public async Task<Timesheet> GetAsync(int id)
        {
            return await _context.Timesheets.SingleAsync(a => a.TimesheetId == id);
        }

        public async Task<IEnumerable<Timesheet>> GetTimesheetsByServicePlanIdAsyn(int id)
        {
            return await _context.Timesheets.Where(a => a.ServicePlanId == id).ToListAsync();
        }
    }
}
