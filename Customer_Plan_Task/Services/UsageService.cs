using Customer_Plan_Task.DTO;
using Customer_Plan_Task.Repositories;
using usage_based_plans.Domain.Entities;

namespace Customer_Plan_Task.Services
{
    public class UsageService
    {

        private readonly ICustomerPlanRepository _repo;
        public UsageService(ICustomerPlanRepository repo)
        {
            _repo = repo;
        }
        public UsageReportResponse report(Guid customerId, int usageCount)
        {
            UsageReportResponse response;

            var CustomerPlan = _repo.GetCustomerPlan(customerId);

            if (CustomerPlan != null)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var expired = today > CustomerPlan.ExpirationDate;
                if (!expired)
                {
                    if ((CustomerPlan.Plan.Limit - CustomerPlan.UsedCount) >= usageCount)
                    {
                        CustomerPlan.UsedCount += usageCount;
                        _repo.Save(CustomerPlan);
                        response = new UsageReportResponse
                        {
                            Type = ResponseCode.Success,
                            Remaining = CustomerPlan.Plan.Limit - CustomerPlan.UsedCount,
                            Reason = "Active Plan"
                        };
                    }
                    else
                    {
                        response = new UsageReportResponse
                        {
                            Type = ResponseCode.Error,
                            Remaining = Math.Max(0, CustomerPlan.Plan.Limit - CustomerPlan.UsedCount),
                            Reason = CustomerPlan.Plan.Limit - CustomerPlan.UsedCount > 0 ? "Active but Not enough Remaining" : "Active Plan ,but Fully Used"
                        };
                    }
                }
                else
                {
                    if (CustomerPlan.GraceCount > 0 && (CustomerPlan.GraceCount - CustomerPlan.GraceUsed) >= usageCount)
                    {
                        CustomerPlan.GraceUsed += usageCount;
                        _repo.Save(CustomerPlan);
                        response = new UsageReportResponse
                        {
                            Type = ResponseCode.Success,
                            Remaining = CustomerPlan.GraceCount - CustomerPlan.GraceUsed,
                            Reason = "Expired and In Grace Period"
                        };
                    }
                    else
                        response = new UsageReportResponse
                        {
                            Type = ResponseCode.Error,
                            Remaining = Math.Max(0, CustomerPlan.GraceCount - CustomerPlan.GraceUsed),
                            Reason = (CustomerPlan.GraceCount - CustomerPlan.GraceUsed == 0) ? "Rejected ,Expired and No Grace" : "Rejected , Expired and no Enough Grace"
                        };
                }
            }
            else
            {
                response = new UsageReportResponse
                {
                    Type = ResponseCode.Error,
                    Remaining = 0,
                    Reason = "Rejected No Plans for Customer"
                };
            }
            return response;
        }


    }
}
