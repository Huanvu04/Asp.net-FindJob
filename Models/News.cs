using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_News")]
    public class News : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NewsID { get; set; }

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
        
        public string? Alias { get; set; }
        public string? Tag { get; set; }
        public string? Meta { get; set; }
        public string? Content { get; set; }

        [StringLength(300)]
        public string? ImageURL { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
