using EmployeeManagement.Models.Entities;
using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeListViewModel> GetListAsync(string? search, int? departmentId, int page, int pageSize);
        Task<Employee?> GetDetailsAsync(int id);
        Task<EmployeeFormViewModel?> GetForEditAsync(int id);

        /// <summary>Fills Departments, City options and State/Country for the form.</summary>
        Task LoadFormDataAsync(EmployeeFormViewModel model);

        Task<bool> IsEmailAvailableAsync(string? email, int id);
        Task<ServiceResult> CreateAsync(EmployeeFormViewModel model);
        Task<ServiceResult> UpdateAsync(EmployeeFormViewModel model);
        Task<bool> DeleteAsync(int id);

        /// <summary>Stored photo file name of an employee, or null.</summary>
        Task<string?> GetPhotoFileNameAsync(int id);
    }
}
