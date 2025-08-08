namespace WeatherApi.Models.Requests
{
    public class QuestionTypeRequest
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActived { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
        public int? CreatedUserID { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedUserID { get; set; }
        public bool IsDeleted { get; set; }
    }
}