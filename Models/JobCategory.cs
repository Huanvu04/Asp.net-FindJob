using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_JobCategory")]
    public class JobCategory : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobCategoryID { get; set; }

        [Required]
        [StringLength(255)]
        public string CategoryName { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? Alias { get; set; }
        
        [StringLength(255)]
        public string? Icon { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Job> Jobs { get; set; } = new HashSet<Job>();
    }
}
