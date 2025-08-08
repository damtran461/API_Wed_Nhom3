using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("Exams")]
    public class Exam
    {
        [Column("ExamId")]
        public int ExamId { get; set; }

        [Column("TestId")]
        public int? TestId { get; set; }

        [Column("AccessCode")]
        public string AccessCode { get; set; } = string.Empty;

        [Column("StartTime")]
        public DateTime? StartTime { get; set; }

        [Column("EndTime")]
        public DateTime? EndTime { get; set; }

        [Column("DurationMinutes")]
        public int? DurationMinutes { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("CreatedBy")]
        public int? CreatedBy { get; set; }

        [Column("Status")]
        public int? Status { get; set; }

    }
}