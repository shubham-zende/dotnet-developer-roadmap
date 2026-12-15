using EmployeeManagement.Models.Entities;
using EmployeeManagement.Models.Enums;

namespace EmployeeManagement.Notifications
{
    public interface INotificationService
    {
        Task NotifyAsync(NotificationEventType eventType, int employeeId, string employeeName, string employeeEmail);

        Task<bool> RetryAsync(int notificationId);

        Task<List<Notification>> GetLatestAsync(int count = 100);
        Task<int> GetUnreadInAppCountAsync();
        Task MarkAllInAppAsReadAsync();
    }
}
