using EmployeeManagement.Models.Enums;

namespace EmployeeManagement.Models.Entities
{
    /// <summary>
    /// One row per (event, channel). Deliberately has no foreign key to Employee so the
    /// notification history survives when an employee is deleted.
    /// </summary>
    public class Notification
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;

        public NotificationEventType EventType { get; set; }

        /// <summary>Channel name, e.g. "Email" or "InApp".</summary>
        public string Channel { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
        public int Attempts { get; set; }
        public string? LastError { get; set; }

        /// <summary>Used by the in-app channel to show unread notifications.</summary>
        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
    }
}
