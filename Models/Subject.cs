using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("Subjects")]
    public class Subject
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("SubjectCode")]
        public string? SubjectCode { get; set; }

        [Column("SubjectName")]
        public string? SubjectName { get; set; }
    }
}