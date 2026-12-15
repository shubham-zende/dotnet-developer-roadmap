using EmployeeManagement.Data;
using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _db;

        public EmployeeRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(
            string? search, int? departmentId, int page, int pageSize)
        {
            // Build the query step by step. Nothing runs in SQL until CountAsync/ToListAsync.
            IQueryable<Employee> query = _db.Employees.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(e => e.Name.Contains(term));   // SQL: Name LIKE '%term%'
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            int totalCount = await query.CountAsync();

            var employees = await query
                .Include(e => e.Department)
                .Include(e => e.City).ThenInclude(c => c.State)
                .OrderByDescending(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (employees, totalCount);
        }

        public Task<Employee?> GetDetailsAsync(int id)
        {
            return _db.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.City).ThenInclude(c => c.State).ThenInclude(s => s.Country)
                .Include(e => e.Experiences)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<Employee?> GetByIdAsync(int id)
        {
            return _db.Employees
                .Include(e => e.Experiences)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<string?> GetPhotoFileNameAsync(int id)
        {
            return _db.Employees
                .Where(e => e.Id == id)
                .Select(e => e.PhotoFileName)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(Employee employee)
        {
            await _db.Employees.AddAsync(employee);
        }

        public void Remove(Employee employee)
        {
            _db.Employees.Remove(employee);
        }

        public Task<bool> EmailExistsAsync(string email, int excludeId = 0)
        {
            return _db.Employees.AnyAsync(e => e.Email == email && e.Id != excludeId);
        }

        public Task SaveChangesAsync()
        {
            return _db.SaveChangesAsync();
        }
    }
}
