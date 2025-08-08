namespace WeatherApi.Models.Responses
{
    public class ExamResponse
    {
        public int ExamId { get; set; }
        public int? TestId { get; set; }
        public string AccessCode { get; set; } = string.Empty;
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? Status { get; set; }
    }
}