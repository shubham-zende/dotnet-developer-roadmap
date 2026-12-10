using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetDetailsAsync(int id);
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        void Remove(Employee employee);
        Task<bool> EmailExistsAsync(string Email, int excludeId = 0);
        Task SaveChangesAsync();
    }
}
