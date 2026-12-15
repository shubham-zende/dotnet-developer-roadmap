using EmployeeManagement.Data;
using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private const string InAppChannel = "InApp";
        private readonly AppDbContext _db;

        public NotificationRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Notification notification)
        {
            await _db.Notifications.AddAsync(notification);
        }

        public Task<Notification?> GetByIdAsync(int id)
        {
            return _db.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        }

        public Task<List<Notification>> GetLatestAsync(int count)
        {
            return _db.Notifications
                .AsNoTracking()
                .OrderByDescending(n => n.Id)
                .Take(count)
                .ToListAsync();
        }

        public Task<int> GetUnreadInAppCountAsync()
        {
            return _db.Notifications.CountAsync(n => n.Channel == InAppChannel && !n.IsRead);
        }

        public async Task MarkAllInAppAsReadAsync()
        {
            var unread = await _db.Notifications
                .Where(n => n.Channel == InAppChannel && !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
            }

            await _db.SaveChangesAsync();
        }

        public Task SaveChangesAsync()
        {
            return _db.SaveChangesAsync();
        }
    }
}
