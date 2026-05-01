namespace Customer_Plan_Task.DTO
{
    public class UsageReportRequest
    {
        public Guid CustomerId { get; set; }
        public int UsageCount { get; set; }

    }
}
