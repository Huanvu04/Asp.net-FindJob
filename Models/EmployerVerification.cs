using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("EmployerVerifications")]
    public class EmployerVerification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string BusinessLicenseNumber { get; set; } = string.Empty;

        public string? VerificationDocumentPath { get; set; }

        [StringLength(450)]
        public string? AccountId { get; set; }

        public bool IsVerified { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("AccountId")]
        public virtual ApplicationUser? Account { get; set; }
        
        public virtual ICollection<Job> Jobs { get; set; } = new HashSet<Job>();
    }
}
