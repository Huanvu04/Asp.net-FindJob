using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_Position")]
    public class Position
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PositionID { get; set; }

        [StringLength(255)]
        public string? PositionName { get; set; }

        public bool IsActive { get; set; } = true;
        
        public virtual ICollection<Job> Jobs { get; set; } = new HashSet<Job>();
    }
}
