using EmployeeManagement.Data;
using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class LookupRepository : ILookupRepository
    {
        private readonly AppDbContext _db;

        public LookupRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Department>> GetDepartmentsAsync()
        {
            return _db.Departments.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
        }

        public Task<List<City>> GetCitiesByPincodeAsync(string pincode)
        {
            return _db.Cities
                .AsNoTracking()
                .Include(c => c.State).ThenInclude(s => s.Country)
                .Where(c => c.Pincodes.Any(p => p.Code == pincode))
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public Task<bool> IsCityInPincodeAsync(int cityId, string pincode)
        {
            return _db.Pincodes.AnyAsync(p => p.Code == pincode && p.CityId == cityId);
        }
    }
}
