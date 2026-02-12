using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Services.TimesheetServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PlatformDemo.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimesheetController : ControllerBase
    {
        private readonly ITimesheetService _timesheetService;
        public TimesheetController(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        // GET: api/<TimesheetController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<TimesheetController>/5
        [HttpGet("{id}")]
        public async Task<Timesheet> Get(int id)
        {
            return await _timesheetService.GetAsync(id);
        }

        [HttpGet("TimesheetsByServicPlanId/{id}")]
        public async Task<IEnumerable<Timesheet>> TimesheetsByServicPlanId(int id)
        {
            return await _timesheetService.GetTimesheetsByServicePlanIdAsync(id);
        }

        // POST api/<TimesheetController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<TimesheetController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<TimesheetController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
