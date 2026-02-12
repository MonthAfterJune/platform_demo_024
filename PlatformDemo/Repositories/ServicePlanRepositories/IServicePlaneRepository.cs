using ClassLibrary.Models;

namespace PlatformDemo.Repositories.ServicePlanRepositories

{
    public interface IServicePlaneRepository
    {
        Task<ServicePlan> GetAsync(int id);
        Task<ServicePlan> GetWithDetailsAsync(int id);
        Task<ServicePlan> CreateAsync(ServicePlan servicePlan);
        Task<IEnumerable<ServicePlan>> GetAllAsync();
        Task<IEnumerable<ServicePlan>> FilterServicePlansAsync(string filter);
    }
}
