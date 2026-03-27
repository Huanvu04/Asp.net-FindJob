using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_JobSkill")]
    public class JobSkill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobSkillID { get; set; }

        public int JobID { get; set; }
        public string? JobSkillName { get; set; }
        
        [ForeignKey("JobID")]
        public virtual Job? Job { get; set; }
    }
}
