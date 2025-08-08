namespace WeatherApi.Models.Responses
{
    public class ExamResultResponse
    {
        public int ResultId { get; set; }
        public int? ExamId { get; set; }
        public int? UserId { get; set; }
        public float? Score { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}