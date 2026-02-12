using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Services.ServicePlanServices;
using PlatformDemo.Services.TimesheetServices;

namespace PlatformDemo.Controllers.UI
{
    public class TimesheetController : Controller
    {
        private readonly ITimesheetService _timesheetService;

        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        public async Task<IActionResult> TimesheetModalPartialView(int serviceplanId)
        {
            var timesheets = await _timesheetService.GetTimesheetsByServicePlanIdAsync(serviceplanId);
            return PartialView(timesheets);
        }
    }
}
