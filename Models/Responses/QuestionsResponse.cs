namespace WeatherApi.Models.Responses
{
    public class QuestionsResponse
    {
        public int Id { get; set; }
        public int SubjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}