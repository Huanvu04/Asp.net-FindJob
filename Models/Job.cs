using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FindJob.Models
{
    [Table("tb_Job")]
    public class Job : CommonAbstract
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int JobID { get; set; }

        [Required]
        [StringLength(255)]
        public string JobTitle { get; set; } = string.Empty;

        public int? CompanyID { get; set; }
        public int? SalaryID { get; set; }
        public int? PositionID { get; set; }
        public int? ExperienceID { get; set; }
        public int? LocationID { get; set; }
        public int? IndustryID { get; set; }
        public int? LevelID { get; set; }
        public int? JobCategoryID { get; set; }
        public int ViewCount { get; set; }
        public int? EmployerVerificationId { get; set; }
        public string? Alias { get; set; }
        
        public string? JobDescription { get; set; }
        public string? JobBenefits { get; set; }
        public string? JobRequirements { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsNow { get; set; } = true;
        public string? UserId { get; set; }
        public DateTime EndDate { get; set; }
        
        public int? Category_Id { get; set; }

        [ForeignKey("CompanyID")]
        public virtual Company? Company { get; set; }
        
        [ForeignKey("SalaryID")]
        public virtual Salary? Salary { get; set; }
        
        [ForeignKey("PositionID")]
        public virtual Position? Position { get; set; }
        
        [ForeignKey("ExperienceID")]
        public virtual Experience? Experience { get; set; }
        
        [ForeignKey("LocationID")]
        public virtual Location? Location { get; set; }
       
        [ForeignKey("LevelID")]
        public virtual Level? Level { get; set; }
        
        [ForeignKey("JobCategoryID")]
        public virtual JobCategory? JobCategory { get; set; }
        
        [ForeignKey("EmployerVerificationId")]
        public virtual EmployerVerification? EmployerVerification { get; set; }
        
        [ForeignKey("Category_Id")]
        public virtual Category? Category { get; set; }

        public virtual ICollection<JobApplication> JobApplications { get; set; } = new HashSet<JobApplication>();
        public virtual ICollection<JobSkill> JobSkills { get; set; } = new HashSet<JobSkill>();
    }
}
