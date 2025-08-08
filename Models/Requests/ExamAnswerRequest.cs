namespace WeatherApi.Models.Requests
{
    public class ExamAnswerRequest
    {
        public int? ResultId { get; set; }
        public int? QuestionId { get; set; }
        public int? AnswerId { get; set; }
    }
}