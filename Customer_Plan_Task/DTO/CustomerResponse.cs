namespace Customer_Plan_Task.DTO
{
    public class CustomerResponse
    {
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? PlanName { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        public int TotalCount { get; set; }
        public int UsedCount { get; set; }
        public int Remaining { get; set; }
        public int GraceCount { get; set; }
        public int GraceUsed { get; set; }
        public int GraceRemaining { get; set; }
    }
}
