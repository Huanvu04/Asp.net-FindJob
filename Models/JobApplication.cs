using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_JobApplication")]
    public class JobApplication : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobApplicationID { get; set; }

        public int JobID { get; set; }
        public int ApplicantID { get; set; }
        public string? CoverLetter { get; set; }
        public string? Note { get; set; }
        
        /// <summary>
        /// Trạng thái xem hồ sơ: 0 = Chưa xem, 1 = Đã xem
        /// </summary>
        public int ViewStatus { get; set; } = 0;

        [ForeignKey("JobID")]
        public virtual Job? Job { get; set; }
        
        [ForeignKey("ApplicantID")]
        public virtual Applicant? Applicant { get; set; }
    }
}
