using FindJob.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "Employer")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.Identity?.Name;
            if (userId == null) return Unauthorized();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null) return NotFound();

            var stats = new
            {
                TotalJobs = await _context.Jobs.CountAsync(j => j.UserId == user.Id),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.UserId == user.Id && j.IsActive && j.IsNow),
                TotalApplications = await _context.JobApplications
                    .CountAsync(ja => ja.Job != null && ja.Job.UserId == user.Id)
            };

            ViewBag.Stats = stats;

            var myJobs = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Location)
                .Where(j => j.UserId == user.Id)
                .OrderByDescending(j => j.CreatedDate)
                .Take(10)
                .ToListAsync();

            return View(myJobs);
        }
    }
}
