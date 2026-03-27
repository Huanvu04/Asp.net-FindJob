using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, ILogger<UsersController> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(u => u.UserName!.Contains(keyword) || u.Email!.Contains(keyword));
            }

            var pageSize = 20;
            var totalUsers = await query.CountAsync();
            var users = await query
                .OrderByDescending(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Get roles for each user
            var usersWithRoles = new List<dynamic>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                usersWithRoles.Add(new { User = user, Roles = roles });
            }

            ViewBag.Keyword = keyword;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);
            ViewBag.TotalUsers = totalUsers;
            ViewBag.UsersWithRoles = usersWithRoles;

            return View(users);
        }

        // GET: Admin/Users/Details/5
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = roles;
            
            // Get related data
            var applicant = await _context.Applicants.FirstOrDefaultAsync(a => a.UserId == id);
            ViewBag.Applicant = applicant;
            
            var jobs = await _context.Jobs.Where(j => j.UserId == id).CountAsync();
            ViewBag.JobsCount = jobs;

            return View(user);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRoles = roles;
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ApplicationUser user, string[]? selectedRoles)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _userManager.FindByIdAsync(id);
                    if (existingUser == null)
                    {
                        return NotFound();
                    }

                    // Update user properties
                    existingUser.UserName = user.UserName;
                    existingUser.Email = user.Email;
                    existingUser.PhoneNumber = user.PhoneNumber;
                    existingUser.EmailConfirmed = user.EmailConfirmed;
                    existingUser.LockoutEnabled = user.LockoutEnabled;
                    
                    if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
                    {
                        existingUser.LockoutEnd = user.LockoutEnd;
                    }

                    var updateResult = await _userManager.UpdateAsync(existingUser);
                    if (!updateResult.Succeeded)
                    {
                        foreach (var error in updateResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        ViewBag.UserRoles = await _userManager.GetRolesAsync(existingUser);
                        ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                        return View(existingUser);
                    }

                    // Update roles
                    var currentRoles = await _userManager.GetRolesAsync(existingUser);
                    var rolesToRemove = currentRoles.Except(selectedRoles ?? Array.Empty<string>());
                    var rolesToAdd = (selectedRoles ?? Array.Empty<string>()).Except(currentRoles);

                    if (rolesToRemove.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(existingUser, rolesToRemove);
                        _logger.LogInformation("Removed roles {Roles} from user {UserId}", string.Join(", ", rolesToRemove), id);
                    }

                    if (rolesToAdd.Any())
                    {
                        await _userManager.AddToRolesAsync(existingUser, rolesToAdd);
                        _logger.LogInformation("Added roles {Roles} to user {UserId}", string.Join(", ", rolesToAdd), id);
                    }

                    // Refresh user claims if this is the currently logged-in user
                    var currentUserId = _userManager.GetUserId(User);
                    if (currentUserId == id)
                    {
                        await _signInManager.RefreshSignInAsync(existingUser);
                        _logger.LogInformation("Refreshed sign-in for user {UserId} to update claims", id);
                    }

                    TempData["SuccessMessage"] = "Cập nhật người dùng thành công!" + 
                        (currentUserId == id && (rolesToAdd.Any() || rolesToRemove.Any()) 
                            ? " Phân quyền đã được cập nhật. Vui lòng đăng xuất và đăng nhập lại để áp dụng thay đổi." 
                            : "");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating user {UserId}", id);
                    ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật người dùng.");
                }
            }

            ViewBag.UserRoles = await _userManager.GetRolesAsync(user);
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return View(user);
        }

        // GET: Admin/Users/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ApplicationUser user, string? password, string[]? selectedRoles)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(password))
                {
                    ModelState.AddModelError("", "Mật khẩu là bắt buộc.");
                    ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
                    return View(user);
                }

                var newUser = new ApplicationUser
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    EmailConfirmed = user.EmailConfirmed,
                    LockoutEnabled = user.LockoutEnabled
                };

                var result = await _userManager.CreateAsync(newUser, password);
                if (result.Succeeded)
                {
                    // Add roles
                    if (selectedRoles != null && selectedRoles.Any())
                    {
                        await _userManager.AddToRolesAsync(newUser, selectedRoles);
                        _logger.LogInformation("Created user {UserId} with roles {Roles}", newUser.Id, string.Join(", ", selectedRoles));
                    }

                    TempData["SuccessMessage"] = "Tạo người dùng thành công!" + 
                        (selectedRoles != null && selectedRoles.Any() 
                            ? " Phân quyền đã được gán. Người dùng cần đăng nhập để sử dụng phân quyền." 
                            : "");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                // Prevent deleting current user
                if (user.Id == _userManager.GetUserId(User))
                {
                    TempData["ErrorMessage"] = "Bạn không thể xóa chính mình.";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Xóa người dùng thành công!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Users/ToggleLock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent locking current user
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "Bạn không thể khóa chính mình.";
                return RedirectToAction(nameof(Index));
            }

            if (user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
            {
                // Unlock
                user.LockoutEnd = null;
                TempData["SuccessMessage"] = "Đã mở khóa người dùng.";
            }
            else
            {
                // Lock
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
                TempData["SuccessMessage"] = "Đã khóa người dùng.";
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }
    }
}