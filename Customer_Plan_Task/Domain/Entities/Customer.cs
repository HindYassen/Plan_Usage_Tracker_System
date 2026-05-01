using Microsoft.Build.Framework;

namespace usage_based_plans.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }

    }
}
