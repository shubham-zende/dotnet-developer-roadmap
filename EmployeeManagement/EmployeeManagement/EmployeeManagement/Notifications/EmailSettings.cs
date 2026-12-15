namespace EmployeeManagement.Notifications
{
    /// <summary>Bound from the "EmailSettings" section of appsettings.json.</summary>
    public class EmailSettings
    {
        public string From { get; set; } = string.Empty;

        public string AdminEmail { get; set; } = string.Empty;

        public bool UsePickupDirectory { get; set; } = true;
        public string PickupDirectory { get; set; } = "App_Data/Emails";

        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
