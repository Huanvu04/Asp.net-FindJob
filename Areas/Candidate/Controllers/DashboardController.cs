using FindJob.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "Candidate")]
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

            var applicant = await _context.Applicants
                .FirstOrDefaultAsync(a => a.UserId == user.Id);

            var myApplications = await _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Location)
                .Where(ja => ja.Applicant != null && ja.Applicant.UserId == user.Id)
                .OrderByDescending(ja => ja.CreatedDate)
                .ToListAsync();

            ViewBag.Applicant = applicant;
            ViewBag.MyApplications = myApplications;

            return View();
        }
    }
}
