namespace usage_based_plans.Domain.Entities
{
    public class Plan
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int Limit { get; set; }
    }
}
