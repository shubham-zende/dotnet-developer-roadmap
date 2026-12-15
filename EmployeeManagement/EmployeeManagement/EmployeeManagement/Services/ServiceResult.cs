namespace EmployeeManagement.Services
{
    /// <summary>
    /// Simple success/failure result returned by services, so the controller can show
    /// the error next to the right form field without the service knowing about ModelState.
    /// </summary>
    public class ServiceResult
    {
        public bool Succeeded { get; private set; }

        /// <summary>Form field the error belongs to ("" = general error at the top of the form).</summary>
        public string ErrorField { get; private set; } = string.Empty;
        public string ErrorMessage { get; private set; } = string.Empty;

        public static ServiceResult Success() => new() { Succeeded = true };

        public static ServiceResult Fail(string field, string message) =>
            new() { Succeeded = false, ErrorField = field, ErrorMessage = message };
    }
}
