namespace WeatherApi.Models.Responses
{
    public class ExamAnswerResponse
    {
        public int ExamAnswerId { get; set; }
        public int? ResultId { get; set; }
        public int? QuestionId { get; set; }
        public int? AnswerId { get; set; }
    }
}