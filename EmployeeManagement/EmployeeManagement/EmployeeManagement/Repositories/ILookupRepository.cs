using EmployeeManagement.Models.Entities;

namespace EmployeeManagement.Repositories
{
    public interface ILookupRepository
    {
        Task<List<Department>> GetDepartmentsAsync();

        Task<List<City>> GetCitiesByPincodeAsync(string pincode);

        Task<bool> IsCityInPincodeAsync(int cityId, string pincode);
    }
}
