using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<JobsController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public JobsController(ApplicationDbContext context, ILogger<JobsController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Admin/Jobs
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            var query = _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.Position)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(j => j.JobTitle.Contains(keyword) || 
                                        j.JobDescription!.Contains(keyword) ||
                                        j.Company!.CompanyName!.Contains(keyword));
            }

            var pageSize = 20;
            var totalJobs = await query.CountAsync();
            var jobs = await query
                .OrderByDescending(j => j.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalJobs / (double)pageSize);
            ViewBag.TotalJobs = totalJobs;

            return View(jobs);
        }

        // GET: Admin/Jobs/Details/5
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
                .Include(j => j.Position)
                .Include(j => j.Experience)
                .Include(j => j.Level)
                .Include(j => j.JobCategory)
                .Include(j => j.JobApplications)
                .ThenInclude(ja => ja.Applicant)
                .FirstOrDefaultAsync(m => m.JobID == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // GET: Admin/Jobs/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                await LoadViewBagData();
                return View(new Job());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Create job page");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải trang thêm việc làm. Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Jobs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JobTitle,CompanyID,SalaryID,PositionID,ExperienceID,LocationID,LevelID,JobCategoryID,JobDescription,JobBenefits,JobRequirements,IsActive,IsNow,EndDate,Category_Id")] Job job, string? skills)
        {
            if (ModelState.IsValid)
            {
                job.CreatedDate = DateTime.Now;
                job.CreatedBy = User.Identity?.Name;
                job.ViewCount = 0;

                _context.Add(job);
                await _context.SaveChangesAsync();

                // Add skills
                if (!string.IsNullOrEmpty(skills))
                {
                    var skillList = skills.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .Distinct();

                    foreach (var skillName in skillList)
                    {
                        var jobSkill = new JobSkill
                        {
                            JobID = job.JobID,
                            JobSkillName = skillName
                        };
                        _context.JobSkills.Add(jobSkill);
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadViewBagData();
            return View(job);
        }

        // GET: Admin/Jobs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.JobSkills)
                .FirstOrDefaultAsync(j => j.JobID == id);
            if (job == null)
            {
                return NotFound();
            }

            // Load existing skills as comma-separated string
            var existingSkills = string.Join(", ", job.JobSkills.Select(js => js.JobSkillName).Where(s => !string.IsNullOrEmpty(s)));
            ViewBag.ExistingSkills = existingSkills;

            await LoadViewBagData();
            return View(job);
        }

        // POST: Admin/Jobs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JobID,JobTitle,CompanyID,SalaryID,PositionID,ExperienceID,LocationID,LevelID,JobCategoryID,JobDescription,JobBenefits,JobRequirements,IsActive,IsNow,EndDate,Category_Id,CreatedDate,CreatedBy")] Job job, string? skills)
        {
            if (id != job.JobID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    job.ModifiedDate = DateTime.Now;
                    job.ModifiedBy = User.Identity?.Name;

                    _context.Update(job);

                    // Remove existing skills
                    var existingSkills = await _context.JobSkills
                        .Where(js => js.JobID == id)
                        .ToListAsync();
                    _context.JobSkills.RemoveRange(existingSkills);

                    // Add new skills
                    if (!string.IsNullOrEmpty(skills))
                    {
                        var skillList = skills.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Where(s => !string.IsNullOrEmpty(s))
                            .Distinct();

                        foreach (var skillName in skillList)
                        {
                            var jobSkill = new JobSkill
                            {
                                JobID = job.JobID,
                                JobSkillName = skillName
                            };
                            _context.JobSkills.Add(jobSkill);
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobExists(job.JobID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            await LoadViewBagData();
            return View(job);
        }

        // GET: Admin/Jobs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .FirstOrDefaultAsync(m => m.JobID == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // POST: Admin/Jobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job != null)
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.JobID == id);
        }

        private async Task LoadViewBagData()
        {
            try
            {
                var companies = await _context.Companies.Where(c => c.IsActive).ToListAsync();
                ViewBag.Companies = companies.Any() 
                    ? new SelectList(companies, "CompanyID", "CompanyName") 
                    : new SelectList(new List<Company>(), "CompanyID", "CompanyName");

                var salaries = await _context.Salaries.ToListAsync();
                ViewBag.Salaries = salaries.Any() 
                    ? new SelectList(salaries, "SalaryID", "SalaryRange") 
                    : new SelectList(new List<Salary>(), "SalaryID", "SalaryRange");

                var positions = await _context.Positions.Where(p => p.IsActive).ToListAsync();
                ViewBag.Positions = positions.Any() 
                    ? new SelectList(positions, "PositionID", "PositionName") 
                    : new SelectList(new List<Position>(), "PositionID", "PositionName");
                
                var locations = await _context.Locations.Where(l => l.IsActive).ToListAsync();
                ViewBag.Locations = locations.Any() 
                    ? new SelectList(locations, "LocationID", "LocationName") 
                    : new SelectList(new List<Location>(), "LocationID", "LocationName");
                
                var experiences = await _context.Experiences.ToListAsync();
                ViewBag.Experiences = experiences.Any() 
                    ? new SelectList(experiences, "ExperienceID", "ExperienceLevel") 
                    : new SelectList(new List<Experience>(), "ExperienceID", "ExperienceLevel");
                
                var levels = await _context.Levels.ToListAsync();
                ViewBag.Levels = levels.Any() 
                    ? new SelectList(levels, "LevelID", "LevelName") 
                    : new SelectList(new List<Level>(), "LevelID", "LevelName");
                
                var jobCategories = await _context.JobCategories.Where(jc => jc.IsActive).ToListAsync();
                ViewBag.JobCategories = jobCategories.Any() 
                    ? new SelectList(jobCategories, "JobCategoryID", "JobCategoryName") 
                    : new SelectList(new List<JobCategory>(), "JobCategoryID", "JobCategoryName");

                var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                ViewBag.Categories = categories.Any() 
                    ? new SelectList(categories, "Id", "Title") 
                    : new SelectList(new List<Category>(), "Id", "Title");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ViewBag data for Job Create/Edit");
                // Set empty SelectLists to prevent null reference
                ViewBag.Companies = new SelectList(new List<Company>(), "CompanyID", "CompanyName");
                ViewBag.Salaries = new SelectList(new List<Salary>(), "SalaryID", "SalaryRange");
                ViewBag.Positions = new SelectList(new List<Position>(), "PositionID", "PositionName");
                ViewBag.Locations = new SelectList(new List<Location>(), "LocationID", "LocationName");
                ViewBag.Experiences = new SelectList(new List<Experience>(), "ExperienceID", "ExperienceLevel");
                ViewBag.Levels = new SelectList(new List<Level>(), "LevelID", "LevelName");
                ViewBag.JobCategories = new SelectList(new List<JobCategory>(), "JobCategoryID", "JobCategoryName");
                ViewBag.Categories = new SelectList(new List<Category>(), "Id", "Title");
            }
        }
    }
}