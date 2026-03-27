using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FindJob.Models;
using FindJob.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace FindJob.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index(string? keyword, int? categoryId, int? locationId, int? salaryId, int? positionId, string? skill)
    {
        try
        {
            _logger.LogDebug("Home Index - Filters: keyword={Keyword}, categoryId={CategoryId}, locationId={LocationId}", 
                keyword, categoryId, locationId);

            // Build query with filters
            var query = _context.Jobs
                .Include(j => j.Company)
                    .ThenInclude(c => c.CompanyImages)
                .Include(j => j.Location)
                .Include(j => j.Salary)
                .Include(j => j.JobCategory)
                .Include(j => j.Position)
                .Include(j => j.JobSkills)
                .Where(j => j.IsActive && j.EndDate >= DateTime.Now);

            // Filter by keyword
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(j => j.JobTitle.Contains(keyword) || 
                                    j.JobDescription != null && j.JobDescription.Contains(keyword) ||
                                    j.Company != null && j.Company.CompanyName.Contains(keyword));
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

            var allJobs = await query
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            _logger.LogDebug("Home Index - Found {Count} jobs", allJobs.Count);

            // Store filter values for view
            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.LocationId = locationId;
            ViewBag.SalaryId = salaryId;
            ViewBag.PositionId = positionId;
            ViewBag.Skill = skill;

            // Load filter options
            ViewBag.JobCategories = await _context.JobCategories
                .Where(jc => jc.IsActive)
                .OrderBy(jc => jc.CategoryName)
                .ToListAsync();

            ViewBag.Locations = await _context.Locations
                .Where(l => l.IsActive)
                .OrderBy(l => l.LocationName)
                .ToListAsync();

            ViewBag.Salaries = await _context.Salaries
                .OrderBy(s => s.SalaryMin)
                .ToListAsync();

            ViewBag.Positions = await _context.Positions
                .Where(p => p.IsActive)
                .OrderBy(p => p.PositionName)
                .ToListAsync();

            // Load distinct skills
            ViewBag.Skills = await _context.JobSkills
                .Where(js => !string.IsNullOrEmpty(js.JobSkillName))
                .Select(js => js.JobSkillName)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            return View(allJobs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Home Index action");
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải dữ liệu. Vui lòng thử lại.";
            return View(new List<Job>());
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogError("Error page accessed. RequestId: {RequestId}", requestId);
        return View(new ErrorViewModel { RequestId = requestId });
    }

    // Action để tạo tài khoản Admin (chỉ dùng trong development)
    [HttpGet]
    public async Task<IActionResult> SeedAdmin()
    {
        try
        {
            // Kiểm tra xem đã có Admin role chưa
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
                _logger.LogInformation("Created Admin role");
            }

            // Kiểm tra xem đã có user Admin123 chưa
            var adminUser = await _userManager.FindByNameAsync("Admin123");
            
            if (adminUser == null)
            {
                // Tạo user mới
                adminUser = new ApplicationUser
                {
                    UserName = "Admin123",
                    Email = "admin@findjob.vn",
                    EmailConfirmed = true,
                    LockoutEnabled = false,
                    CreatedDate = DateTime.Now,
                    FullName = "Administrator"
                };

                var result = await _userManager.CreateAsync(adminUser, "Admin123");
                
                if (result.Succeeded)
                {
                    // Gán role Admin
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    _logger.LogInformation("Created Admin user: Admin123");
                    
                    TempData["SuccessMessage"] = "Đã tạo tài khoản Admin thành công! Username: Admin123, Password: Admin123. Vui lòng đăng nhập để sử dụng phân quyền Admin.";
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to create Admin user: {Errors}", errors);
                    TempData["ErrorMessage"] = $"Không thể tạo tài khoản Admin: {errors}";
                }
            }
            else
            {
                // User đã tồn tại, kiểm tra role
                var isInRole = await _userManager.IsInRoleAsync(adminUser, "Admin");
                if (!isInRole)
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    _logger.LogInformation("Added Admin role to existing user: Admin123");
                    
                    // Refresh sign-in if this user is currently logged in
                    var currentUserId = _userManager.GetUserId(User);
                    if (currentUserId == adminUser.Id)
                    {
                        await _signInManager.RefreshSignInAsync(adminUser);
                        _logger.LogInformation("Refreshed sign-in for Admin123 to update claims");
                        TempData["SuccessMessage"] = "Đã gán role Admin cho tài khoản Admin123. Phân quyền đã được cập nhật ngay lập tức!";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Đã gán role Admin cho tài khoản Admin123. Vui lòng đăng xuất và đăng nhập lại để sử dụng phân quyền Admin.";
                    }
                }
                else
                {
                    // Reset password về Admin123
                    var token = await _userManager.GeneratePasswordResetTokenAsync(adminUser);
                    var resetResult = await _userManager.ResetPasswordAsync(adminUser, token, "Admin123");
                    
                    if (resetResult.Succeeded)
                    {
                        TempData["SuccessMessage"] = "Tài khoản Admin đã tồn tại. Đã reset password về: Admin123";
                    }
                    else
                    {
                        TempData["WarningMessage"] = "Tài khoản Admin đã tồn tại với role Admin. Password hiện tại không được reset.";
                    }
                }
            }

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding Admin user");
            TempData["ErrorMessage"] = $"Lỗi khi tạo tài khoản Admin: {ex.Message}";
            return RedirectToAction("Index");
        }
    }
}
