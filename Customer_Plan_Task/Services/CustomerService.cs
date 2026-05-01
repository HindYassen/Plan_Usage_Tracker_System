using Customer_Plan_Task.DTO;
using Customer_Plan_Task.Repositories;
using usage_based_plans.Domain.Entities;

namespace Customer_Plan_Task.Services
{
    public class CustomerService
    {
        private readonly ICustomerPlanRepository _repo;
        public CustomerService(ICustomerPlanRepository repo)
        {
            _repo = repo;
        }
        public List<CustomerResponse> GetAll()
        {
            return _repo.GetAllCustomersWithPlan();
        }
        public CustomerResponse? GetCustomerById(Guid id)
        {
            return  _repo.GetCustomerById(id);
        }

    }
}
