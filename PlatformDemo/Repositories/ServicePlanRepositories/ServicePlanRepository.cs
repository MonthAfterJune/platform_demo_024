using ClassLibrary.DataContext;
using ClassLibrary.Models;
using Microsoft.EntityFrameworkCore;
using PlatformDemo.Repositories.ServicePlanRepositories;

namespace PlatformDemo.Repositories.ServicePlanRepository
{
    public class ServicePlanRepository : IServicePlaneRepository
    {
        private readonly AppDbContext _context;
        public ServicePlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServicePlan> CreateAsync(ServicePlan servicePlan)
        {
            _context.ServicePlans.AddAsync(servicePlan);
            await _context.SaveChangesAsync();
            return servicePlan; 
        }

        public async Task<IEnumerable<ServicePlan>> FilterServicePlansAsync(string filter)
        {
            // the filtered value will refer to service plan's Id and description
            var res = await _context.ServicePlans
                .Where(b => b.ServicePlanDescription.ToLower().Contains(filter) 
                || b.ServicePlanId.ToString().Contains(filter))
                .Include(a => a.Timesheets)
                .ToListAsync();
            return res;
        }

        public async Task<IEnumerable<ServicePlan>> GetAllAsync()
        {
            var res = await _context.ServicePlans.Include(a=>a.Timesheets).ToListAsync();
            return res;
        }

        public Task<ServicePlan> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ServicePlan> GetWithDetailsAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
