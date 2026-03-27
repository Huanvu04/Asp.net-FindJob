using FindJob.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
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
            var stats = new
            {
                TotalJobs = await _context.Jobs.CountAsync(),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive && j.IsNow),
                TotalCompanies = await _context.Companies.CountAsync(),
                TotalApplicants = await _context.Applicants.CountAsync(),
                TotalApplications = await _context.JobApplications.CountAsync(),
                TotalUsers = await _context.Users.CountAsync()
            };

            ViewBag.Stats = stats;

            var recentJobs = await _context.Jobs
                .Include(j => j.Company)
                .OrderByDescending(j => j.CreatedDate)
                .Take(10)
                .ToListAsync();

            return View(recentJobs);
        }
    }
}
