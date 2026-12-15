using System.Net;
using System.Net.Mail;
using EmployeeManagement.Models.Entities;
using Microsoft.Extensions.Options;

namespace EmployeeManagement.Notifications
{
    public class EmailNotificationChannel : INotificationChannel
    {
        private readonly EmailSettings _settings;
        private readonly IWebHostEnvironment _env;

        public EmailNotificationChannel(IOptions<EmailSettings> settings, IWebHostEnvironment env)
        {
            _settings = settings.Value;
            _env = env;
        }

        public string Name => "Email";

        public async Task SendAsync(Notification notification)
        {
            using var message = new MailMessage(_settings.From, _settings.AdminEmail)
            {
                Subject = $"Employee Management: {notification.EventType}",
                Body = notification.Message
            };

            using var client = new SmtpClient();

            if (_settings.UsePickupDirectory)
            {
                // Local/demo mode: the email is written as a .eml file you can open in Outlook.
                var folder = Path.Combine(_env.ContentRootPath, _settings.PickupDirectory);
                Directory.CreateDirectory(folder);
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = folder;
            }
            else
            {
                client.Host = _settings.Host;
                client.Port = _settings.Port;
                client.EnableSsl = _settings.EnableSsl;
                if (!string.IsNullOrEmpty(_settings.UserName))
                {
                    client.Credentials = new NetworkCredential(_settings.UserName, _settings.Password);
                }
            }

            // Any SMTP problem throws here; NotificationService catches it and marks the row Failed.
            await client.SendMailAsync(message);
        }
    }
}
