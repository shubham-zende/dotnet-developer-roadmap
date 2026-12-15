using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Notifications
{
    
    public interface INotificationChannel
    {
        string Name { get; }

        Task SendAsync(Notification notification);
    }
}
