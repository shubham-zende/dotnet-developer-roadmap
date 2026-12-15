using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.ViewModels
{
    /// <summary>
    /// Backs the Create and Edit forms. We never bind the Employee entity directly
    /// (that would allow over-posting, e.g. someone posting CreatedAt or PhotoFileName).
    /// </summary>
    public class EmployeeFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Employee Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid Email Address.")]
        [StringLength(256)]
        // [Remote] calls EmployeeController.IsEmailAvailable via AJAX as the user types.
        // AdditionalFields sends Id too, so on Edit the employee's own email is not "taken".
        [Remote(action: "IsEmailAvailable", controller: "Employee",
                AdditionalFields = nameof(Id),
                ErrorMessage = "This Email Address is already registered.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a Department.")]
        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Pincode is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be exactly 6 digits.")]
        public string Pincode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a City.")]
        [Display(Name = "City")]
        public int? CityId { get; set; }

        public string? StateName { get; set; }
        public string? CountryName { get; set; }

        [Display(Name = "Profile Photo")]
        public IFormFile? Photo { get; set; }

        public bool HasPhoto { get; set; }

        public List<ExperienceViewModel> Experiences { get; set; } = new();

        public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();
        public List<CityOptionViewModel> CityOptions { get; set; } = new();
    }
}
