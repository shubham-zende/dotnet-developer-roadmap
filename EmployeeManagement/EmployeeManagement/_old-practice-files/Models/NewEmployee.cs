using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class NewEmployee
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage ="Employee Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter vaild Email Address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department name is required")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(18,60)]
        public int Age { get; set; }

        [Required(ErrorMessage ="DOB is required.")]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(0,1000000000)]
        public decimal Salary { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

    }
}
