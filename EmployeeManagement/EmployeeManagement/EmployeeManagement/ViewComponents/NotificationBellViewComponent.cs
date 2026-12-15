using EmployeeManagement.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.ViewComponents
{
    /// <summary>Navbar bell with the number of unread in-app notifications (used in _Layout).</summary>
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly INotificationService _notificationService;

        public NotificationBellViewComponent(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int unread = await _notificationService.GetUnreadInAppCountAsync();
            return View(unread);
        }
    }
}
