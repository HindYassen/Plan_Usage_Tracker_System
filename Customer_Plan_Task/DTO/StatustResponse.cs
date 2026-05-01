namespace Customer_Plan_Task.DTO
{
    public class StatustResponse
    {
        public bool isExpired { get; set; }
        public bool inGracePeriod { get; set; }
        public int remaining { get; set; }
        public int graceRemaining { get; set; }
        public bool isOverused { get; set; }

    }
}
