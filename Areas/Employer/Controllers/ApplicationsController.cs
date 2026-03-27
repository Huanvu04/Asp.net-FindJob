using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "Employer")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(ApplicationDbContext context, ILogger<ApplicationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private string GetUserId() => User.Identity?.Name ?? "";

        // GET: Employer/Applications
        public async Task<IActionResult> Index(int? jobId)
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

            var query = _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Applicant)
                .Where(ja => ja.Job != null && ja.Job.UserId == user.Id)
                .AsQueryable();

            if (jobId.HasValue)
            {
                query = query.Where(ja => ja.JobID == jobId);
            }

            var applications = await query
                .OrderByDescending(ja => ja.CreatedDate)
                .ToListAsync();

            ViewBag.JobId = jobId;
            ViewBag.Jobs = await _context.Jobs
                .Where(j => j.UserId == user.Id)
                .ToListAsync();

            return View(applications);
        }

        // GET: Employer/Applications/Details/5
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

            var application = await _context.JobApplications
                .Include(ja => ja.Job)
                .Include(ja => ja.Applicant)
                .FirstOrDefaultAsync(m => m.JobApplicationID == id && m.Job != null && m.Job.UserId == user.Id);

            if (application == null)
            {
                return NotFound();
            }

            // Đánh dấu hồ sơ này đã xem (theo từng JobApplication riêng lẻ)
            if (application.ViewStatus == 0)
            {
                application.ViewStatus = 1;
                application.ModifiedDate = DateTime.Now;
                application.ModifiedBy = userId;
                await _context.SaveChangesAsync();
            }

            return View(application);
        }
    }
}