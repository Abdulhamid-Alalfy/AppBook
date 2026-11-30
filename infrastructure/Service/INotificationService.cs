using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface INotificationService
    {
        Task<int> CreateNotificationAsync(string userId, string title, string message, NotificationType type = NotificationType.General, string? targetUrl = null, int? orderId = null);
        Task<NotificationListResponseVM> GetUserNotificationsAsync(string userId, int take = 15);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> MarkAsReadAsync(int notificationId, string userId);
        Task<bool> MarkAllAsReadAsync(string userId);
    }

    public class NotificationService : INotificationService
    {
        private readonly DB _context;

        public NotificationService(DB context)
        {
            _context = context;
        }

        public async Task<int> CreateNotificationAsync(string userId, string title, string message, NotificationType type = NotificationType.General, string? targetUrl = null, int? orderId = null)
        {
            try
            {
                var notification = new UserNotification
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Type = type,
                    TargetUrl = targetUrl,
                    OrderId = orderId,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                _context.UserNotifications.Add(notification);
                await _context.SaveChangesAsync();
                return notification.Id;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<NotificationListResponseVM> GetUserNotificationsAsync(string userId, int take = 15)
        {
            var query = _context.UserNotifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt);

            var unreadCount = await _context.UserNotifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);

            var notifications = await query
                .Take(take)
                .Select(n => new UserNotificationVM
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    TargetUrl = n.TargetUrl,
                    OrderId = n.OrderId,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            // Calculate human friendly time-ago in Arabic
            foreach (var notif in notifications)
            {
                NormalizeLegacyOrderNotification(notif);
                notif.TimeAgo = GetArabicTimeAgo(notif.CreatedAt);
            }

            return new NotificationListResponseVM
            {
                UnreadCount = unreadCount,
                Notifications = notifications
            };
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.UserNotifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, string userId)
        {
            var notif = await _context.UserNotifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

            if (notif == null) return false;

            if (!notif.IsRead)
            {
                notif.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> MarkAllAsReadAsync(string userId)
        {
            var unread = await _context.UserNotifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            if (!unread.Any()) return true;

            foreach (var notif in unread)
            {
                notif.IsRead = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        private static void NormalizeLegacyOrderNotification(UserNotificationVM notification)
        {
            var decodedTitle = DecodeLegacyUnicode(notification.Title).TrimStart('`');
            var decodedMessage = DecodeLegacyUnicode(notification.Message);

            if (decodedTitle == notification.Title && decodedMessage == notification.Message)
            {
                return;
            }

            var orderNumber = Regex.Match(
                $"{decodedTitle} {decodedMessage}",
                @"#?(ORD-[A-Za-z0-9-]+)",
                RegexOptions.IgnoreCase).Groups[1].Value;

            if (!string.IsNullOrEmpty(orderNumber))
            {
                notification.Title = "تم إنشاء الطلب";
                notification.Message = $"تم إنشاء طلبك رقم #{orderNumber} بنجاح، وهو الآن قيد المعالجة. سنعلمك عند شحنه.";
                notification.Type = NotificationType.OrderProcessing;
                return;
            }

            notification.Title = decodedTitle;
            notification.Message = decodedMessage;
        }

        private static string DecodeLegacyUnicode(string value)
        {
            return Regex.Replace(value, @"u([0-9a-fA-F]{4})", match =>
                ((char)Convert.ToInt32(match.Groups[1].Value, 16)).ToString());
        }

        private static string GetArabicTimeAgo(DateTime dateTime)
        {
            var span = DateTime.Now - dateTime;

            if (span.TotalSeconds < 60)
                return "الآن";

            if (span.TotalMinutes < 2)
                return "منذ دقيقة";

            if (span.TotalMinutes < 60)
                return $"منذ {(int)span.TotalMinutes} دقائق";

            if (span.TotalHours < 2)
                return "منذ ساعة";

            if (span.TotalHours < 24)
                return $"منذ {(int)span.TotalHours} ساعات";

            if (span.TotalDays < 2)
                return "أمس";

            if (span.TotalDays < 7)
                return $"منذ {(int)span.TotalDays} أيام";

            return dateTime.ToString("yyyy-MM-dd");
        }
    }
}
