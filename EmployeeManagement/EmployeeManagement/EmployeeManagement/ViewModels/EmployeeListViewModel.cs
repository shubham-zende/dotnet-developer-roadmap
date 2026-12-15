using EmployeeManagement.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.ViewModels
{
    public class EmployeeListViewModel
    {
        public static readonly int[] AllowedPageSizes = { 10, 20, 50 };

        public List<Employee> Employees { get; set; } = new();

        public string? Search { get; set; }
        public int? DepartmentId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public int FirstItemNumber => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
        public int LastItemNumber => Math.Min(Page * PageSize, TotalCount);

        public IEnumerable<SelectListItem> Departments { get; set; } = new List<SelectListItem>();
    }
}
