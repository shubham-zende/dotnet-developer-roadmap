using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.ViewModels
{
    /// <summary>
    /// One past-employment row on the employee form.
    /// IValidatableObject lets us write rules that compare two fields (Start vs End date).
    /// </summary>
    public class ExperienceViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Company Name is required.")]
        [StringLength(150)]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Designation is required.")]
        [StringLength(100)]
        public string Designation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        [StringLength(1000)]
        [Display(Name = "Job Description")]
        public string? JobDescription { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var today = DateTime.Today;

            if (StartDate.HasValue && StartDate.Value.Date > today)
            {
                yield return new ValidationResult("Start Date cannot be in the future.", new[] { nameof(StartDate) });
            }

            if (EndDate.HasValue && EndDate.Value.Date > today)
            {
                yield return new ValidationResult("End Date cannot be in the future.", new[] { nameof(EndDate) });
            }

            if (StartDate.HasValue && EndDate.HasValue && EndDate.Value.Date < StartDate.Value.Date)
            {
                yield return new ValidationResult("End Date must be on or after Start Date.", new[] { nameof(EndDate) });
            }
        }
    }
}
