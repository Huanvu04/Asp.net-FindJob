using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(ApplicationDbContext context, ILogger<ApplicationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Applications
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            var query = _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Applicant)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(ja => ja.Applicant!.FullName!.Contains(keyword) ||
                                         ja.Job!.JobTitle.Contains(keyword));
            }

            var pageSize = 20;
            var totalApplications = await query.CountAsync();
            var applications = await query
                .OrderByDescending(ja => ja.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalApplications / (double)pageSize);
            ViewBag.TotalApplications = totalApplications;

            return View(applications);
        }

        // GET: Admin/Applications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var application = await _context.JobApplications
                .Include(ja => ja.Job)
                .ThenInclude(j => j.Company)
                .Include(ja => ja.Applicant)
                .FirstOrDefaultAsync(m => m.JobApplicationID == id);

            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }
    }
}