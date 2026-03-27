using FindJob.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyImage> CompanyImages { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobSkill> JobSkills { get; set; }
        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<EmployerVerification> EmployerVerifications { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<Job>()
                .HasOne(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Location)
                .WithMany(l => l.Jobs)
                .HasForeignKey(j => j.LocationID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Position)
                .WithMany(p => p.Jobs)
                .HasForeignKey(j => j.PositionID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Salary)
                .WithMany(s => s.Jobs)
                .HasForeignKey(j => j.SalaryID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Experience)
                .WithMany(e => e.Jobs)
                .HasForeignKey(j => j.ExperienceID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.Level)
                .WithMany(l => l.Jobs)
                .HasForeignKey(j => j.LevelID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Job>()
                .HasOne(j => j.JobCategory)
                .WithMany(jc => jc.Jobs)
                .HasForeignKey(j => j.JobCategoryID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<JobSkill>()
                .HasOne(js => js.Job)
                .WithMany(j => j.JobSkills)
                .HasForeignKey(js => js.JobID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobApplication>()
                .HasOne(ja => ja.Job)
                .WithMany(j => j.JobApplications)
                .HasForeignKey(ja => ja.JobID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobApplication>()
                .HasOne(ja => ja.Applicant)
                .WithMany(a => a.JobApplications)
                .HasForeignKey(ja => ja.ApplicantID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CompanyImage>()
                .HasOne(ci => ci.Company)
                .WithMany(c => c.CompanyImages)
                .HasForeignKey(ci => ci.CompanyID)
                .OnDelete(DeleteBehavior.Cascade);

            // JobID - không có relationship, chỉ là property thường (nullable)
            // Logo công ty không cần link với Job cụ thể
            // Không cần config gì thêm cho JobID vì đã bỏ navigation property Job

            builder.Entity<Applicant>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<EmployerVerification>()
                .HasOne(ev => ev.Account)
                .WithMany()
                .HasForeignKey(ev => ev.AccountId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SavedJob>()
                .HasOne(sj => sj.User)
                .WithMany()
                .HasForeignKey(sj => sj.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SavedJob>()
                .HasOne(sj => sj.Job)
                .WithMany()
                .HasForeignKey(sj => sj.JobID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
