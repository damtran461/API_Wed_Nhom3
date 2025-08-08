using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("Answers")]
    public class Answer
    {
        [Column("AnswerId")]
        public int AnswerId { get; set; }

        [Column("QuestionId")]
        public int? QuestionId { get; set; }

        [Column("Content")]
        public string Content { get; set; } = string.Empty;

        [Column("IsCorrect")]
        public bool? IsCorrect { get; set; }
    }
}