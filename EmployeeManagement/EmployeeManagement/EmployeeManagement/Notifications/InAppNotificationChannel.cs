using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Notifications
{
    public class InAppNotificationChannel : INotificationChannel
    {
        public string Name => "InApp";

        public Task SendAsync(Notification notification)
        {
            notification.IsRead = false;
            return Task.CompletedTask;
        }
    }
}
