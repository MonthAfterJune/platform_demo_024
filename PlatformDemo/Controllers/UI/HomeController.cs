using ClassLibrary.DataContext;
using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Models;
using PlatformDemo.Services.ServicePlanServices;
using PlatformDemo.Services.TimesheetServices;
using System.Diagnostics;

namespace PlatformDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IServicePlanService _servicePlanService;
        private readonly ITimesheetService _timesheetService;
        private readonly AppDbContext _context;
        public HomeController(ILogger<HomeController> logger, IServicePlanService servicePlanService, ITimesheetService timesheetService, AppDbContext context)
        {
            _logger = logger;
            _servicePlanService = servicePlanService;
            _timesheetService = timesheetService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Test Task
        /// </summary>
        /// <returns></returns>
    }
}
