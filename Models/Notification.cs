using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_Notification")]
    public class Notification : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NotificationID { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Message { get; set; }

        [StringLength(200)]
        public string? Type { get; set; } // "Application", "Job", "System", etc.

        public bool IsRead { get; set; } = false;

        public int? RelatedId { get; set; } // ID của JobApplication, Job, etc.

        [StringLength(50)]
        public string? RelatedType { get; set; } // "JobApplication", "Job", etc.

        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
    }
}