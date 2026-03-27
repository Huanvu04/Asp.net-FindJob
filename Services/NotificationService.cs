using FindJob.Data;
using FindJob.Models;
using Microsoft.EntityFrameworkCore;

namespace FindJob.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateNotificationAsync(string userId, string title, string message, string type, int? relatedId = null, string? relatedType = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                IsRead = false,
                RelatedId = relatedId,
                RelatedType = relatedType,
                CreatedDate = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task NotifyJobApplicationAsync(string employerUserId, int jobApplicationId, string applicantName, string jobTitle)
        {
            await CreateNotificationAsync(
                employerUserId,
                "Có ứng viên mới ứng tuyển",
                $"Ứng viên {applicantName} đã ứng tuyển cho vị trí {jobTitle}",
                "Application",
                jobApplicationId,
                "JobApplication"
            );
        }

        public async Task NotifyApplicationStatusAsync(string candidateUserId, int jobApplicationId, string jobTitle, string status)
        {
            await CreateNotificationAsync(
                candidateUserId,
                "Cập nhật trạng thái ứng tuyển",
                $"Đơn ứng tuyển của bạn cho vị trí {jobTitle} đã được cập nhật: {status}",
                "Application",
                jobApplicationId,
                "JobApplication"
            );
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(string userId, bool unreadOnly = false, int take = 20)
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId)
                .AsQueryable();

            if (unreadOnly)
            {
                query = query.Where(n => !n.IsRead);
            }

            return await query
                .OrderByDescending(n => n.CreatedDate)
                .Take(take)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationID == notificationId && n.UserId == userId);

            if (notification != null)
            {
                notification.IsRead = true;
                notification.ModifiedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }
    }
}