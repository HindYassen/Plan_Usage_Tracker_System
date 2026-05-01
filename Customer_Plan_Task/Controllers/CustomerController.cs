using Customer_Plan_Task.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customer_Plan_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;
        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet]
        public IActionResult GetAllCustomersWithPlan()
        {
            var customers = _customerService.GetAll();
            return Ok(customers);
        }

        [HttpGet("{customerId:guid}")]
        public IActionResult GetCustomerById(Guid customerId)
        {
            var customerPlan = _customerService.GetCustomerById(customerId);
            return Ok(customerPlan);
        }
    }
}
