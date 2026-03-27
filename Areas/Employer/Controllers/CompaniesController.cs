using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "Employer")]
    public class CompaniesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CompaniesController> _logger;

        public CompaniesController(ApplicationDbContext context, ILogger<CompaniesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private string GetUserId() => User.Identity?.Name ?? "";

        // GET: Employer/Companies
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

            // Lấy các công ty của user này
            var companies = await _context.Companies
                .Where(c => c.CreatedBy == user.Id || c.CreatedBy == userId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(companies);
        }

        // GET: Employer/Companies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employer/Companies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompanyName,CompanyDescription,CompanyEmail,CompanyAddress")] Company company)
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

            if (ModelState.IsValid)
            {
                company.IsActive = true;
                company.CreatedDate = DateTime.Now;
                company.CreatedBy = user.Id;

                _context.Add(company);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Tạo công ty thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(company);
        }

        // GET: Employer/Companies/Edit/5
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

            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyID == id && (c.CreatedBy == user.Id || c.CreatedBy == userId));

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        // POST: Employer/Companies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CompanyID,CompanyName,CompanyDescription,CompanyEmail,CompanyAddress,IsActive,CreatedDate,CreatedBy")] Company company)
        {
            if (id != company.CompanyID)
            {
                return NotFound();
            }

            var userId = GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return NotFound();
            }

            // Kiểm tra quyền sở hữu
            var existingCompany = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyID == id && (c.CreatedBy == user.Id || c.CreatedBy == userId));

            if (existingCompany == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existingCompany.CompanyName = company.CompanyName;
                    existingCompany.CompanyDescription = company.CompanyDescription;
                    existingCompany.CompanyEmail = company.CompanyEmail;
                    existingCompany.CompanyAddress = company.CompanyAddress;
                    existingCompany.IsActive = company.IsActive;
                    existingCompany.ModifiedDate = DateTime.Now;
                    existingCompany.ModifiedBy = userId;

                    _context.Update(existingCompany);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật công ty thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompanyExists(company.CompanyID))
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

            return View(company);
        }

        // GET: Employer/Companies/Details/5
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

            var company = await _context.Companies
                .Include(c => c.CompanyImages)
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.CompanyID == id && (c.CreatedBy == user.Id || c.CreatedBy == userId));

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        private bool CompanyExists(int id)
        {
            return _context.Companies.Any(e => e.CompanyID == id);
        }
    }
}
