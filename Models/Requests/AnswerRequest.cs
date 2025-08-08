namespace WeatherApi.Models.Requests
{
    public class AnswerRequest
    {
        public int? QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool? IsCorrect { get; set; }
    }
}