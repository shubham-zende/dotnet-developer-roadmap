namespace EmployeeManagement.Models.Entities
{
    /// <summary>
    /// State and Country are not stored here: they are reached through City → State → Country.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public string Pincode { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City City { get; set; } = null!;

        /// <summary>Stored file name (GUID based) of the profile photo, if any.</summary>
        public string? PhotoFileName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<EmployeeExperience> Experiences { get; set; } = new List<EmployeeExperience>();
    }
}
