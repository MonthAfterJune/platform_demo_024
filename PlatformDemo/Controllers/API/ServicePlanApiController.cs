using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Services.ServicePlanServices;
using ClassLibrary.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PlatformDemo.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePlanApiController : ControllerBase
    {
        private readonly IServicePlanService _service;
        public ServicePlanApiController(IServicePlanService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServicePlan>> Get(int id)
        {
            var model = await _service.GetAsync(id);
            return Ok(model);
        }

        [HttpGet("ServicePlans")]
        public async Task<ActionResult<IEnumerable<ServicePlan>>> ServicePlans(int id)
        {
            var models = await _service.GetAllAsync();
            return Ok(models);
        }

        // POST api/<ServicePlanController>
        [HttpPost]
        public async Task<ActionResult<ServicePlan>> Post([FromBody] ServicePlan servicePlan)
        {

            var res = await _service.CreateAsync(servicePlan);
            return Ok(res);
        }
    }
}
