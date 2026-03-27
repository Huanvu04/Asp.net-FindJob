using FindJob.Data;
using FindJob.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FindJob.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService? _notificationService;

        public NotificationsController(ApplicationDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _notificationService = serviceProvider.GetService<NotificationService>();
        }

        private string GetUserId() => User.Identity?.Name ?? "";

        // GET: Notifications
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

            var notifications = _notificationService != null 
                ? await _notificationService.GetUserNotificationsAsync(user.Id, unreadOnly: false, take: 50)
                : new List<FindJob.Models.Notification>();
            var unreadCount = _notificationService != null 
                ? await _notificationService.GetUnreadCountAsync(user.Id)
                : 0;

            ViewBag.UnreadCount = unreadCount;
            return View(notifications);
        }

        // POST: Notifications/MarkAsRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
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

            if (_notificationService != null)
            {
                await _notificationService.MarkAsReadAsync(id, user.Id);
            }
            return Ok();
        }

        // GET: Notifications/UnreadCount
        [HttpGet]
        public async Task<IActionResult> UnreadCount()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { count = 0 });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
            if (user == null)
            {
                return Json(new { count = 0 });
            }

            var count = _notificationService != null 
                ? await _notificationService.GetUnreadCountAsync(user.Id)
                : 0;
            return Json(new { count });
        }
    }
}