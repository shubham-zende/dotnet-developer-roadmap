using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Repositories
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<Notification?> GetByIdAsync(int id);
        Task<List<Notification>> GetLatestAsync(int count);
        Task<int> GetUnreadInAppCountAsync();
        Task MarkAllInAppAsReadAsync();
        Task SaveChangesAsync();
    }
}
