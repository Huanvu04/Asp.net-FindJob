using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_CompanyImage")]
    public class CompanyImage : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyImageID { get; set; }

        public int CompanyID { get; set; }
        public int? JobID { get; set; } // Nullable - Logo công ty không cần JobID (giữ lại để tương thích database)

        [StringLength(255)]
        public string? ImageURL { get; set; }
        
        public bool IsDefault { get; set; }

        [ForeignKey("CompanyID")]
        public virtual Company? Company { get; set; }
        
        // Không có navigation property Job để tránh conflict với EF
    }
}
