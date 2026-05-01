
using System.ComponentModel.DataAnnotations;

namespace usage_based_plans.Domain.Entities
{

    public class CustomerPlan
    {
        public Guid Id { get; set; }

        [Required]
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [Required]
        public Guid PlanId { get; set; }
        public Plan? Plan { get; set; }

        public int UsedCount { get; set; }
        public int GraceCount { get; set; }
        public int GraceUsed { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly ExpirationDate { get; set; }

    }
}
