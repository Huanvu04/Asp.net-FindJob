using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_Level")]
    public class Level
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LevelID { get; set; }

        [StringLength(255)]
        public string? LevelName { get; set; }
        
        public virtual ICollection<Job> Jobs { get; set; } = new HashSet<Job>();
    }
}
