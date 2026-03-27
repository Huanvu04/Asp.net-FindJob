using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "Employer")]
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<JobsController> _logger;

        public JobsController(ApplicationDbContext context, ILogger<JobsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private string GetUserId() => User.Identity?.Name ?? "";

        // GET: Employer/Jobs
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.Position)
                .Where(j => j.UserId == user.Id)
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            return View(jobs);
        }

        // GET: Employer/Jobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.Position)
                .Include(j => j.JobApplications)
                .ThenInclude(ja => ja.Applicant)
                .FirstOrDefaultAsync(m => m.JobID == id && m.UserId == user.Id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // GET: Employer/Jobs/Create
        public async Task<IActionResult> Create()
        {
            await LoadViewBagData();
            return View();
        }

        // POST: Employer/Jobs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JobTitle,CompanyID,SalaryID,PositionID,ExperienceID,LocationID,LevelID,JobCategoryID,JobDescription,JobBenefits,JobRequirements,IsActive,IsNow,EndDate,Category_Id")] Job job, string? skills)
        {
            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                job.UserId = user.Id;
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

        // GET: Employer/Jobs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.JobSkills)
                .FirstOrDefaultAsync(j => j.JobID == id && j.UserId == user.Id);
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

        // POST: Employer/Jobs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JobID,JobTitle,CompanyID,SalaryID,PositionID,ExperienceID,LocationID,LevelID,JobCategoryID,JobDescription,JobBenefits,JobRequirements,IsActive,IsNow,EndDate,Category_Id,CreatedDate,CreatedBy,UserId")] Job job, string? skills)
        {
            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            if (id != job.JobID || job.UserId != user.Id)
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

        // GET: Employer/Jobs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(m => m.JobID == id && m.UserId == user.Id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        // POST: Employer/Jobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FirstOrDefaultAsync(j => j.JobID == id && j.UserId == user.Id);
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
            ViewBag.Companies = new SelectList(await _context.Companies.Where(c => c.IsActive).ToListAsync(), "CompanyID", "CompanyName");
            ViewBag.Salaries = new SelectList(await _context.Salaries.ToListAsync(), "SalaryID", "SalaryRange");
            ViewBag.Positions = new SelectList(await _context.Positions.Where(p => p.IsActive).ToListAsync(), "PositionID", "PositionName");
            var locations = await _context.Locations.Where(l => l.IsActive).ToListAsync();
            ViewBag.Locations = new SelectList(locations, "LocationID", "LocationName");
            var experiences = await _context.Experiences.ToListAsync();
            ViewBag.Experiences = new SelectList(experiences, "ExperienceID", "ExperienceLevel");
            var levels = await _context.Levels.ToListAsync();
            ViewBag.Levels = new SelectList(levels, "LevelID", "LevelName");
            ViewBag.JobCategories = new SelectList(await _context.JobCategories.Where(jc => jc.IsActive).ToListAsync(), "JobCategoryID", "CategoryName");
            ViewBag.Categories = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Title");
        }

        // API: Create Company
        [HttpPost]
        public async Task<IActionResult> CreateCompany(string companyName, string? companyDescription = null, string? companyEmail = null, string? companyAddress = null)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                return Json(new { success = false, message = "Tên công ty không được để trống" });
            }

            try
            {
                var company = new Company
                {
                    CompanyName = companyName.Trim(),
                    CompanyDescription = companyDescription,
                    CompanyEmail = companyEmail,
                    CompanyAddress = companyAddress,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name
                };

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = company.CompanyID, name = company.CompanyName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating company");
                return Json(new { success = false, message = "Lỗi khi tạo công ty: " + ex.Message });
            }
        }

        // API: Create Location
        [HttpPost]
        public async Task<IActionResult> CreateLocation(string locationName)
        {
            if (string.IsNullOrWhiteSpace(locationName))
            {
                return Json(new { success = false, message = "Tên địa điểm không được để trống" });
            }

            try
            {
                var location = new Location
                {
                    LocationName = locationName.Trim(),
                    IsActive = true
                };

                _context.Locations.Add(location);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = location.LocationID, name = location.LocationName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating location");
                return Json(new { success = false, message = "Lỗi khi tạo địa điểm: " + ex.Message });
            }
        }

        // API: Create Position
        [HttpPost]
        public async Task<IActionResult> CreatePosition(string positionName)
        {
            if (string.IsNullOrWhiteSpace(positionName))
            {
                return Json(new { success = false, message = "Tên vị trí không được để trống" });
            }

            try
            {
                var position = new Position
                {
                    PositionName = positionName.Trim(),
                    IsActive = true
                };

                _context.Positions.Add(position);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = position.PositionID, name = position.PositionName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating position");
                return Json(new { success = false, message = "Lỗi khi tạo vị trí: " + ex.Message });
            }
        }

        // API: Create Salary
        [HttpPost]
        public async Task<IActionResult> CreateSalary(string salaryRange, int? salaryMin = null, int? salaryMax = null)
        {
            if (string.IsNullOrWhiteSpace(salaryRange))
            {
                return Json(new { success = false, message = "Mức lương không được để trống" });
            }

            try
            {
                var salary = new Salary
                {
                    SalaryRange = salaryRange.Trim(),
                    SalaryMin = salaryMin ?? 0,
                    SalaryMax = salaryMax ?? 0
                };

                _context.Salaries.Add(salary);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = salary.SalaryID, name = salary.SalaryRange });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating salary");
                return Json(new { success = false, message = "Lỗi khi tạo mức lương: " + ex.Message });
            }
        }

        // API: Create Job Category
        [HttpPost]
        public async Task<IActionResult> CreateJobCategory(string jobCategoryName, string? jobCategoryDescription = null)
        {
            if (string.IsNullOrWhiteSpace(jobCategoryName))
            {
                return Json(new { success = false, message = "Tên ngành nghề không được để trống" });
            }

            try
            {
                var jobCategory = new JobCategory
                {
                    CategoryName = jobCategoryName.Trim(),
                    Alias = jobCategoryDescription,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name
                };

                _context.JobCategories.Add(jobCategory);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = jobCategory.JobCategoryID, name = jobCategory.CategoryName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating job category");
                return Json(new { success = false, message = "Lỗi khi tạo ngành nghề: " + ex.Message });
            }
        }

        // API: Create Experience
        [HttpPost]
        public async Task<IActionResult> CreateExperience(string experienceLevel)
        {
            if (string.IsNullOrWhiteSpace(experienceLevel))
            {
                return Json(new { success = false, message = "Mức kinh nghiệm không được để trống" });
            }

            try
            {
                var experience = new Experience
                {
                    ExperienceLevel = experienceLevel.Trim()
                };

                _context.Experiences.Add(experience);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = experience.ExperienceID, name = experience.ExperienceLevel });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating experience");
                return Json(new { success = false, message = "Lỗi khi tạo kinh nghiệm: " + ex.Message });
            }
        }

        // API: Create Level
        [HttpPost]
        public async Task<IActionResult> CreateLevel(string levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
            {
                return Json(new { success = false, message = "Tên cấp bậc không được để trống" });
            }

            try
            {
                var level = new Level
                {
                    LevelName = levelName.Trim()
                };

                _context.Levels.Add(level);
                await _context.SaveChangesAsync();

                return Json(new { success = true, id = level.LevelID, name = level.LevelName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating level");
                return Json(new { success = false, message = "Lỗi khi tạo cấp bậc: " + ex.Message });
            }
        }
    }
}