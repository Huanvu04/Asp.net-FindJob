using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<JobsController> _logger;

        public JobsController(ApplicationDbContext context, ILogger<JobsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Jobs
        public async Task<IActionResult> Index(string? keyword, int? categoryId, int? locationId, int? salaryId, int? positionId, string? skill, int page = 1)
        {
            var query = _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.JobCategory)
                .Include(j => j.Position)
                .Include(j => j.JobSkills)
                .Where(j => j.IsActive && j.IsNow && j.EndDate >= DateTime.Now);

            // Filter by keyword
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(j => j.JobTitle.Contains(keyword) || 
                                        j.JobDescription!.Contains(keyword));
            }

            // Filter by category
            if (categoryId.HasValue)
            {
                query = query.Where(j => j.JobCategoryID == categoryId);
            }

            // Filter by location
            if (locationId.HasValue)
            {
                query = query.Where(j => j.LocationID == locationId);
            }

            // Filter by salary
            if (salaryId.HasValue)
            {
                query = query.Where(j => j.SalaryID == salaryId);
            }

            // Filter by position
            if (positionId.HasValue)
            {
                query = query.Where(j => j.PositionID == positionId);
            }

            // Filter by skill
            if (!string.IsNullOrEmpty(skill))
            {
                query = query.Where(j => j.JobSkills.Any(js => js.JobSkillName != null && js.JobSkillName.Contains(skill)));
            }

            var pageSize = 12;
            var totalJobs = await query.CountAsync();
            var jobs = await query
                .OrderByDescending(j => j.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.LocationId = locationId;
            ViewBag.SalaryId = salaryId;
            ViewBag.PositionId = positionId;
            ViewBag.Skill = skill;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalJobs / (double)pageSize);
            ViewBag.TotalJobs = totalJobs;

            // Load filter options
            ViewBag.JobCategories = await _context.JobCategories
                .Where(jc => jc.IsActive)
                .ToListAsync();

            ViewBag.Locations = await _context.Locations
                .Where(l => l.IsActive)
                .ToListAsync();

            ViewBag.Salaries = await _context.Salaries.ToListAsync();
            ViewBag.Positions = await _context.Positions
                .Where(p => p.IsActive)
                .ToListAsync();

            // Load distinct skills
            ViewBag.Skills = await _context.JobSkills
                .Where(js => !string.IsNullOrEmpty(js.JobSkillName))
                .Select(js => js.JobSkillName)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            return View(jobs);
        }

        // GET: Jobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Company)
                    .ThenInclude(c => c.CompanyImages)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.JobCategory)
                .Include(j => j.Position)
                .Include(j => j.Experience)
                .Include(j => j.Level)
                .Include(j => j.JobSkills)
                .FirstOrDefaultAsync(m => m.JobID == id);

            if (job == null)
            {
                return NotFound();
            }

            // Increase view count
            job.ViewCount++;
            _context.Update(job);
            await _context.SaveChangesAsync();

            // Kiểm tra user đã apply job này chưa (nếu user đã đăng nhập và là Candidate)
            bool hasApplied = false;
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Candidate"))
            {
                var userName = User.Identity.Name;
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
                if (user != null)
                {
                    var applicant = await _context.Applicants.FirstOrDefaultAsync(a => a.UserId == user.Id);
                    if (applicant != null)
                    {
                        hasApplied = await _context.JobApplications
                            .AnyAsync(ja => ja.JobID == job.JobID && ja.ApplicantID == applicant.ApplicantID);
                    }
                }
            }
            ViewBag.HasApplied = hasApplied;

            // Get related jobs
            var relatedJobs = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Where(j => j.JobCategoryID == job.JobCategoryID && 
                           j.JobID != job.JobID && 
                           j.IsActive && 
                           j.IsNow && 
                           j.EndDate >= DateTime.Now)
                .Take(6)
                .ToListAsync();

            ViewBag.RelatedJobs = relatedJobs;

            return View(job);
        }
    }
}
