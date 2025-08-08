namespace WeatherApi.Models.Requests
{
    public class ExamResultRequest
    {
        public int? ExamId { get; set; }
        public int? UserId { get; set; }
        public float? Score { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}