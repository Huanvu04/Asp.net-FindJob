using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Controllers
{
    [Authorize]
    public class SavedJobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SavedJobsController> _logger;

        public SavedJobsController(ApplicationDbContext context, ILogger<SavedJobsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private async Task<string> GetUserIdAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
                return string.Empty;

            var userName = User.Identity.Name;
            if (string.IsNullOrEmpty(userName))
                return string.Empty;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            return user?.Id ?? string.Empty;
        }

        // POST: SavedJobs/Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int jobId)
        {
            _logger.LogDebug("SavedJobs Toggle - Starting. JobId: {JobId}", jobId);
            
            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("SavedJobs Toggle - User not authenticated. JobId: {JobId}", jobId);
                return Json(new { success = false, message = "Chưa đăng nhập" });
            }

            _logger.LogDebug("SavedJobs Toggle - UserId: {UserId}, JobId: {JobId}", userId, jobId);

            try
            {
                var existing = await _context.SavedJobs
                    .FirstOrDefaultAsync(sj => sj.JobID == jobId && sj.UserId == userId);

                if (existing != null)
                {
                    // Đã lưu rồi -> Xóa (bỏ lưu)
                    _logger.LogDebug("SavedJobs Toggle - Found existing saved job. Removing. SavedJobId: {SavedJobId}, JobId: {JobId}", existing.SavedJobID, jobId);
                    _context.SavedJobs.Remove(existing);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("SavedJobs Toggle - Successfully removed saved job. UserId: {UserId}, JobId: {JobId}", userId, jobId);
                    return Json(new { success = true, isSaved = false, message = "Đã bỏ lưu việc làm" });
                }
                else
                {
                    // Chưa lưu -> Thêm vào danh sách lưu
                    var savedJob = new SavedJob
                    {
                        UserId = userId,
                        JobID = jobId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = User.Identity.Name
                    };

                    _logger.LogDebug("SavedJobs Toggle - Creating new saved job. UserId: {UserId}, JobId: {JobId}", userId, jobId);
                    _context.SavedJobs.Add(savedJob);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("SavedJobs Toggle - Successfully saved job. SavedJobId: {SavedJobId}, UserId: {UserId}, JobId: {JobId}", savedJob.SavedJobID, userId, jobId);
                    return Json(new { success = true, isSaved = true, message = "Đã lưu việc làm" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SavedJobs Toggle - Error toggling saved job. UserId: {UserId}, JobId: {JobId}, Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
                    userId, jobId, ex.Message, ex.StackTrace);
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // GET: SavedJobs/Check
        [HttpGet]
        public async Task<IActionResult> Check(int jobId)
        {
            _logger.LogDebug("SavedJobs Check - Starting. JobId: {JobId}", jobId);
            
            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogDebug("SavedJobs Check - User not authenticated. JobId: {JobId}", jobId);
                return Json(new { isSaved = false });
            }

            var isSaved = await _context.SavedJobs
                .AnyAsync(sj => sj.JobID == jobId && sj.UserId == userId);

            _logger.LogDebug("SavedJobs Check - UserId: {UserId}, JobId: {JobId}, IsSaved: {IsSaved}", userId, jobId, isSaved);
            return Json(new { isSaved });
        }

        // GET: SavedJobs/GetCount
        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            _logger.LogDebug("SavedJobs GetCount - Starting");
            
            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogDebug("SavedJobs GetCount - User not authenticated");
                return Json(new { count = 0 });
            }

            var count = await _context.SavedJobs
                .CountAsync(sj => sj.UserId == userId);

            _logger.LogDebug("SavedJobs GetCount - UserId: {UserId}, Count: {Count}", userId, count);
            return Json(new { count });
        }

        // GET: SavedJobs
        public async Task<IActionResult> Index()
        {
            _logger.LogDebug("SavedJobs Index - Starting");
            
            var userId = await GetUserIdAsync();
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("SavedJobs Index - User not authenticated");
                return RedirectToAction("Login", "Account");
            }

            _logger.LogDebug("SavedJobs Index - UserId: {UserId}", userId);

            try
            {
                var savedJobs = await _context.SavedJobs
                    .Include(sj => sj.Job)
                    .ThenInclude(j => j.Company)
                    .Include(sj => sj.Job)
                    .ThenInclude(j => j.Location)
                    .Include(sj => sj.Job)
                    .ThenInclude(j => j.Salary)
                    .Where(sj => sj.UserId == userId)
                    .OrderByDescending(sj => sj.CreatedDate)
                    .ToListAsync();

                _logger.LogInformation("SavedJobs Index - Found {Count} saved jobs for UserId: {UserId}", savedJobs.Count, userId);
                return View(savedJobs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SavedJobs Index - Error loading saved jobs. UserId: {UserId}, Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
                    userId, ex.Message, ex.StackTrace);
                throw;
            }
        }
    }
}
