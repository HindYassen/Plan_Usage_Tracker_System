using Customer_Plan_Task.DTO;
using Customer_Plan_Task.Services;
using Microsoft.AspNetCore.Mvc;

namespace Customer_Plan_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsageController : ControllerBase
    {
        private readonly UsageService _usageService;
        public UsageController(UsageService usageService)
        {
            _usageService = usageService;
        }

        [HttpPost("report")]
        public IActionResult report([FromBody] UsageReportRequest request)
        {
            if (request.UsageCount <= 0)
                return BadRequest("Usage count must be greater than zero");

            var result = _usageService.report(request.CustomerId, request.UsageCount);
            return Ok(result);
        }
    }
}
