using Customer_Plan_Task.DTO;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using usage_based_plans.Domain.Entities;
using usage_based_plans.Infrastructure.Presistence;

namespace Customer_Plan_Task.Repositories
{
    public class CustomerPlanRepository : ICustomerPlanRepository
    {
        private readonly AppDbContext _dbContext;

        public CustomerPlanRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public CustomerPlan? GetCustomerPlan(Guid customerId)
        {
            return _dbContext.CustomerPlans
                              .Include(cp => cp.Plan)
                              .Include(cp => cp.Customer).FirstOrDefault(p => p.CustomerId == customerId);
        }
        public List<CustomerResponse> GetAllCustomersWithPlan()
        {
            return _dbContext.CustomerPlans
                              .Include(cp => cp.Plan)
                              .Include(cp => cp.Customer)
                              .Select(cp => new CustomerResponse
                              {
                                  CustomerId = cp.Customer.Id,
                                  CustomerName = cp.Customer.Name,
                                  PlanName = cp.Plan != null ? cp.Plan.Name : "No Plan",
                                  StartDate = cp.StartDate,
                                  ExpirationDate = cp.ExpirationDate,
                                  Email = cp.Customer.Email,
                                  MobileNumber = cp.Customer.MobileNumber,
                                  TotalCount = cp.Plan.Limit,
                                  UsedCount = cp.UsedCount,
                                  Remaining = cp.Plan.Limit - cp.UsedCount,
                                  GraceCount = cp.GraceCount,
                                  GraceUsed = cp.GraceUsed,
                                  GraceRemaining = cp.GraceCount - cp.GraceUsed,
                              })
                              .ToList();
        }

        public void Save(CustomerPlan plan)
        {
            _dbContext.CustomerPlans.Update(plan);
            _dbContext.SaveChanges();
        }

        public CustomerResponse? GetCustomerById(Guid customerId)
        {
            var plan = _dbContext.CustomerPlans
                             .Include(cp => cp.Plan)
                             .Include(cp => cp.Customer)
                .FirstOrDefault(cp => cp.CustomerId == customerId);

            if (plan == null)
                return null;

            var today = DateOnly.FromDateTime(DateTime.Today);

            return new CustomerResponse
            {
                CustomerId = plan.Customer.Id,
                CustomerName = plan.Customer.Name,
                PlanName = plan.Plan?.Name,
                StartDate = plan.StartDate,
                ExpirationDate = plan.ExpirationDate,
                Email = plan.Customer.Email,
                MobileNumber = plan.Customer.MobileNumber,
                TotalCount = plan.Plan.Limit,
                UsedCount = plan.UsedCount,
                Remaining = plan.Plan.Limit - plan.UsedCount,
                GraceCount = plan.GraceCount,
                GraceUsed = plan.GraceUsed,
                GraceRemaining = plan.GraceCount - plan.GraceUsed,
            };
        }
    }
}
