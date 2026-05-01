using System.Text.Json.Serialization;

namespace Customer_Plan_Task.DTO
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ResponseCode
    {
        Success = 0,
        Error = 1,
    }
    public class UsageReportResponse
    {
        public int Remaining { get; set; }
        public string? Reason { get; set; }
        public ResponseCode Type { get; set; }

    }
}
