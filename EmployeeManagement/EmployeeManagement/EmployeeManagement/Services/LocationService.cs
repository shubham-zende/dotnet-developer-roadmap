using System.Text.RegularExpressions;
using EmployeeManagement.Repositories;
using EmployeeManagement.ViewModels;

namespace EmployeeManagement.Services
{
    /// <summary>
    /// Pincode → City → State → Country lookup using our own master tables
    /// (Pincodes, Cities, States, Countries). No external API, so it works offline
    /// and is fast; the seed data has a few sample pincodes.
    /// </summary>
    public class LocationService : ILocationService
    {
        private readonly ILookupRepository _lookups;

        public LocationService(ILookupRepository lookups)
        {
            _lookups = lookups;
        }

        public async Task<List<CityOptionViewModel>> GetCitiesByPincodeAsync(string? pincode)
        {
            if (string.IsNullOrWhiteSpace(pincode) || !Regex.IsMatch(pincode.Trim(), @"^\d{6}$"))
            {
                return new List<CityOptionViewModel>();
            }

            var cities = await _lookups.GetCitiesByPincodeAsync(pincode.Trim());

            return cities.Select(c => new CityOptionViewModel
            {
                CityId = c.Id,
                CityName = c.Name,
                StateName = c.State.Name,
                CountryName = c.State.Country.Name
            }).ToList();
        }

        public Task<bool> IsCityInPincodeAsync(int cityId, string pincode)
        {
            return _lookups.IsCityInPincodeAsync(cityId, pincode.Trim());
        }
    }
}
