using ClassLibrary.Models;
using PlatformDemo.Repositories.ServicePlanRepositories;

namespace PlatformDemo.Services.ServicePlanServices
{
    public class ServicePlanService : IServicePlanService
    {
        private readonly IServicePlaneRepository _servicePlanRepository;
        public ServicePlanService(IServicePlaneRepository servicePlanRepository)
        {
            _servicePlanRepository = servicePlanRepository;
        }

        public Task<ServicePlan> CreateAsync(ServicePlan servicePlan)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ServicePlan>> FilterServicePlansAsync(string filter)
        {
            // if search bar is empty, then fetch all the service plans.
            // Else, get the filtered service plans
            if (string.IsNullOrEmpty(filter)) 
            {
                return await _servicePlanRepository.GetAllAsync();
            }
            return await _servicePlanRepository.FilterServicePlansAsync(filter);
        }

        public async Task<IEnumerable<ServicePlan>> GetAllAsync()
        {
            return await _servicePlanRepository.GetAllAsync();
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
