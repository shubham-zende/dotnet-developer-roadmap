using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    /// <summary>JSON endpoint used by the employee form's JavaScript for the Pincode lookup.</summary>
    public class LocationController : Controller
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        // GET /Location/ByPincode?pincode=411033
        // -> [{ "cityId": 3, "cityName": "Pimpri", "stateName": "Maharashtra", "countryName": "India" }, ...]
        [HttpGet]
        public async Task<IActionResult> ByPincode(string? pincode)
        {
            var cities = await _locationService.GetCitiesByPincodeAsync(pincode);
            return Json(cities);
        }
    }
}
