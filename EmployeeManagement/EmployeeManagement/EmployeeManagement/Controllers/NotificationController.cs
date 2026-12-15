using EmployeeManagement.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    /// <summary>In-app notification list + delivery log of all channels (with Retry for failures).</summary>
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index()
        {
            var notifications = await _notificationService.GetLatestAsync(100);
            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            await _notificationService.MarkAllInAppAsReadAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retry(int id)
        {
            bool sent = await _notificationService.RetryAsync(id);
            TempData[sent ? "Success" : "Error"] = sent
                ? "Notification sent successfully."
                : "Retry failed. Check the error message and settings.";
            return RedirectToAction(nameof(Index));
        }
    }
}
