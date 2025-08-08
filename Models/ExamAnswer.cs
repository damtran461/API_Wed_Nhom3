using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("ExamAnswers")]
    public class ExamAnswer
    {
        [Column("ExamAnswerId")]
        public int ExamAnswerId { get; set; }

        [Column("ResultId")]
        public int? ResultId { get; set; }

        [Column("QuestionId")]
        public int? QuestionId { get; set; }

        [Column("AnswerId")]
        public int? AnswerId { get; set; }
    }
}