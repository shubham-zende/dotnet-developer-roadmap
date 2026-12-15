using EmployeeManagement.Models.Entities;
using EmployeeManagement.Models.Enums;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Notifications
{
    /// <summary>
    /// Sends one notification per registered channel and records the result of each.
    ///
    /// Flow for every channel:
    ///   1. Save a Notification row with Status = Pending.
    ///   2. Call channel.SendAsync().
    ///   3. Success -> Status = Sent.  Exception -> Status = Failed + error message.
    ///
    /// Each channel has its own try/catch, so one failing channel (e.g. SMTP down)
    /// does not stop the others, and nothing is thrown back to EmployeeService.
    /// The employee is saved BEFORE NotifyAsync is called, so it is never rolled back.
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly IEnumerable<INotificationChannel> _channels;
        private readonly INotificationRepository _repository;
        private readonly ILogger<NotificationService> _logger;

        // ASP.NET Core DI gives us ALL registered INotificationChannel implementations here.
        public NotificationService(
            IEnumerable<INotificationChannel> channels,
            INotificationRepository repository,
            ILogger<NotificationService> logger)
        {
            _channels = channels;
            _repository = repository;
            _logger = logger;
        }

        public async Task NotifyAsync(NotificationEventType eventType, int employeeId, string employeeName, string employeeEmail)
        {
            var message = BuildMessage(eventType, employeeName, employeeEmail);

            foreach (var channel in _channels)
            {
                try
                {
                    var notification = new Notification
                    {
                        EmployeeId = employeeId,
                        EmployeeName = employeeName,
                        EventType = eventType,
                        Channel = channel.Name,
                        Message = message,
                        Status = NotificationStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _repository.AddAsync(notification);
                    await _repository.SaveChangesAsync();

                    await SendThroughChannelAsync(channel, notification);
                }
                catch (Exception ex)
                {
                    // Even saving the notification row failed (e.g. DB issue). Log and move on.
                    _logger.LogError(ex, "Could not create {Channel} notification for employee {EmployeeId}",
                        channel.Name, employeeId);
                }
            }
        }

        public async Task<bool> RetryAsync(int notificationId)
        {
            var notification = await _repository.GetByIdAsync(notificationId);
            if (notification == null || notification.Status != NotificationStatus.Failed)
            {
                return false;
            }

            var channel = _channels.FirstOrDefault(c => c.Name == notification.Channel);
            if (channel == null)
            {
                return false;
            }

            await SendThroughChannelAsync(channel, notification);
            return notification.Status == NotificationStatus.Sent;
        }

        public Task<List<Notification>> GetLatestAsync(int count = 100) => _repository.GetLatestAsync(count);

        public Task<int> GetUnreadInAppCountAsync() => _repository.GetUnreadInAppCountAsync();

        public Task MarkAllInAppAsReadAsync() => _repository.MarkAllInAppAsReadAsync();

        private async Task SendThroughChannelAsync(INotificationChannel channel, Notification notification)
        {
            notification.Attempts++;

            try
            {
                await channel.SendAsync(notification);

                notification.Status = NotificationStatus.Sent;
                notification.SentAt = DateTime.UtcNow;
                notification.LastError = null;
            }
            catch (Exception ex)
            {
                notification.Status = NotificationStatus.Failed;
                notification.LastError = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;

                _logger.LogWarning(ex, "{Channel} notification {NotificationId} failed", channel.Name, notification.Id);
            }

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not update status of notification {NotificationId}", notification.Id);
            }
        }

        private static string BuildMessage(NotificationEventType eventType, string name, string email)
        {
            return eventType switch
            {
                NotificationEventType.EmployeeCreated => $"New employee {name} ({email}) was added.",
                NotificationEventType.EmployeeUpdated => $"Employee {name} ({email}) was updated.",
                NotificationEventType.EmployeeDeleted => $"Employee {name} ({email}) was deleted.",
                _ => $"Employee {name} ({email}): {eventType}"
            };
        }
    }
}
