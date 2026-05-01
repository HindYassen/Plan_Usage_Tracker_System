using Customer_Plan_Task.DTO;
using usage_based_plans.Domain.Entities;

namespace Customer_Plan_Task.Repositories
{
    public interface ICustomerPlanRepository
    {
        CustomerPlan? GetCustomerPlan(Guid customerId);
        List<CustomerResponse> GetAllCustomersWithPlan();
        void Save(CustomerPlan plan);
        CustomerResponse? GetCustomerById(Guid customerId);
    }
}
