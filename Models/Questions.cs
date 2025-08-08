using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("Questions")]
    public class Questions
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("SubjectId")]
        public int SubjectId { get; set; }

        [Column("Content")]
        public string Content { get; set; } = string.Empty;

        [Column("CreatedBy")]
        public int CreatedBy { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("Title")]
        public string Title { get; set; } = string.Empty;
    }
}