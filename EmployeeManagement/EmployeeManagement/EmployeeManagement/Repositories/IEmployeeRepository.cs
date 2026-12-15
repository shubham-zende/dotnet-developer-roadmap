using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Repositories
{
    /// <summary>
    /// All database access for employees goes through here, so the service layer
    /// never writes EF Core queries itself.
    /// </summary>
    public interface IEmployeeRepository
    {
        Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(string? search, int? departmentId, int page, int pageSize);

        Task<Employee?> GetDetailsAsync(int id);

        Task<Employee?> GetByIdAsync(int id);

        Task<string?> GetPhotoFileNameAsync(int id);
        Task AddAsync(Employee employee);
        void Remove(Employee employee);
        Task<bool> EmailExistsAsync(string email, int excludeId = 0);
        Task SaveChangesAsync();
    }
}
