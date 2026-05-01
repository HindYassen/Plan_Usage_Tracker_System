using Customer_Plan_Task.DTO;
using Customer_Plan_Task.Repositories;

namespace Customer_Plan_Task.Services
{
    public class StatusService
    {
        private readonly ICustomerPlanRepository _repo;
        public StatusService(ICustomerPlanRepository repo)
        {
            _repo = repo;
        }
        public StatustResponse GetStatus(Guid customerId)
        {
            StatustResponse response;

            var CustomerPlan = _repo.GetCustomerPlan(customerId);
            if (CustomerPlan == null)
                return response = new StatustResponse();

            var today = DateOnly.FromDateTime(DateTime.Today);
            var expired = today > CustomerPlan.ExpirationDate;


            return response = new StatustResponse
            {
                isExpired = expired,
                inGracePeriod = CustomerPlan.GraceCount - CustomerPlan.GraceUsed > 0,
                remaining = CustomerPlan.Plan.Limit - CustomerPlan.UsedCount,
                graceRemaining = CustomerPlan.GraceCount - CustomerPlan.GraceUsed,
                isOverused = CustomerPlan.Plan.Limit - CustomerPlan.UsedCount > 0 ? false : true,
            };

        }
    }
}
