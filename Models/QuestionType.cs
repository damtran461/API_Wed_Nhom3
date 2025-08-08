using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApi.Models
{
    [Table("QuestionType")]
    public class QuestionType
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("Code")]
        public string Code { get; set; } = string.Empty;

        [Column("Name")]
        public string Name { get; set; } = string.Empty;

        [Column("Description")]
        public string Description { get; set; } = string.Empty;

        [Column("IsActived")]
        public bool? IsActived { get; set; }

        [Column("CreatedDate")]
        public DateTime? CreatedDate { get; set; }

        [Column("CreatedUserID")]
        public int? CreatedUserID { get; set; }

        [Column("UpdatedDate")]
        public DateTime? UpdatedDate { get; set; }

        [Column("UpdatedUserID")]
        public int? UpdatedUserID { get; set; }

        [Column("IsDeleted")]
        public bool IsDeleted { get; set; } = false;

    }
}