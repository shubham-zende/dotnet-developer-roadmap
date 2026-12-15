namespace EmployeeManagement.ViewModels
{
    /// <summary>
    /// One city for a pincode. Returned as JSON to the form's JavaScript and also used
    /// to render the City dropdown on the server (e.g. after a validation error).
    /// </summary>
    public class CityOptionViewModel
    {
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
    }
}
