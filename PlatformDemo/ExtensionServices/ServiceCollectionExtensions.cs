using PlatformDemo.Repositories.ServicePlanRepositories;
using PlatformDemo.Repositories.ServicePlanRepository;
using PlatformDemo.Repositories.TimesheetRepositories;
using PlatformDemo.Services.ServicePlanServices;
using PlatformDemo.Services.TimesheetServices;

namespace PlatformDemo.ExtensionServices
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
        {
            services.AddScoped<IServicePlanService, ServicePlanService>();
            services.AddScoped<IServicePlaneRepository, ServicePlanRepository>();
            services.AddScoped<ITimesheetService, TimesheetService>();
            services.AddScoped<ITimesheetRepository, TimesheetRepository>();

            return services;
        }
    }
}
