using ClassLibrary.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Services.ServicePlanServices;
using PlatformDemo.Services.TimesheetServices;

namespace PlatformDemo.Controllers.UI
{
    public class ServicePlanController : Controller
    {
        private readonly ILogger<ServicePlanController> _logger;
        private readonly IServicePlanService _servicePlanService;
        public ServicePlanController(ILogger<ServicePlanController> logger, IServicePlanService servicePlanService)
        {
            _logger = logger;
            _servicePlanService = servicePlanService;
        }

        public async Task<IActionResult> FilterServicePlan(string filter)
        {
            var servicePLans = await _servicePlanService.FilterServicePlansAsync(filter);
            return PartialView("ServicePlanPartialView", servicePLans);
        }

        // This will be my mainview when running the program
        public async Task<IActionResult> ServicePlanView()
        {
            var servicePLans = await _servicePlanService.GetAllAsync();
            return View(servicePLans);
        }
    }
}
