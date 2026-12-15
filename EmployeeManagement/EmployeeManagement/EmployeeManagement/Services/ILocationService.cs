using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services
{
    public interface ILocationService
    {
        /// <summary>Cities for a pincode. Empty list when the pincode is invalid or unknown.</summary>
        Task<List<CityOptionViewModel>> GetCitiesByPincodeAsync(string? pincode);

        Task<bool> IsCityInPincodeAsync(int cityId, string pincode);
    }
}
