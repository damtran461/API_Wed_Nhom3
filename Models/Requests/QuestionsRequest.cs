namespace WeatherApi.Models.Requests
{
    public class QuestionsRequest
    {
        public int SubjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
    }
}