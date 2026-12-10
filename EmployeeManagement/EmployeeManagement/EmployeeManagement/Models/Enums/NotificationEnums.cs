namespace EmployeeManagement.Models.Enums
{
    public enum NotificationEventType
    {
        EmployeeCreated = 1,
        EmployeeUpdated = 2,
        EmployeeDeleted = 3
    }

    public enum NotificationStatus
    {
        Pending = 1,
        Sent = 2,
        Failed = 3
    }
}
