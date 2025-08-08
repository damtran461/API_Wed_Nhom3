using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("ExamResults")]
    public class ExamResult
    {
        [Key]
        [Column("ResultId")]
        public int ResultId { get; set; }

        [Column("ExamId")]
        public int? ExamId { get; set; }

        [Column("UserId")]
        public int? UserId { get; set; }

        [Column("Score")]
        public float? Score { get; set; }

        [Column("SubmittedAt")]
        public DateTime? SubmittedAt { get; set; }
    }
}