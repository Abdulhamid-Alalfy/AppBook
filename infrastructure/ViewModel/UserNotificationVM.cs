using System;
using Domin.Models;

namespace infrastructure.ViewModel
{
    public class UserNotificationVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string? TargetUrl { get; set; }
        public int? OrderId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class NotificationListResponseVM
    {
        public int UnreadCount { get; set; }
        public List<UserNotificationVM> Notifications { get; set; } = new List<UserNotificationVM>();
    }
}
