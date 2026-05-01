using Customer_Plan_Task.DTO;
using Customer_Plan_Task.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using usage_based_plans.Domain.Entities;

namespace Customer_Plan_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly StatusService _statusService;
        public PlanController(StatusService statusService)
        {
            _statusService = statusService;
        }


        [HttpGet("status/{customerId:guid}")]
        public IActionResult GetStatus(Guid customerId)
        {
            var result = _statusService.GetStatus(customerId);
            return Ok(result);
        }
    }
}
