using EmployeeManagement.Models.Entities;
using EmployeeManagement.Models.Enums;
using EmployeeManagement.Notifications;
using EmployeeManagement.Repositories;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    /// <summary>
    /// Business logic for employees. The controller only handles HTTP (ModelState, views,
    /// redirects); every rule lives here: unique email, city-belongs-to-pincode, photo,
    /// experience add/edit/remove and notifications.
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private const string EmailTakenMessage = "This Email Address is already registered.";

        private readonly IEmployeeRepository _employees;
        private readonly ILookupRepository _lookups;
        private readonly ILocationService _locationService;
        private readonly IPhotoService _photoService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            IEmployeeRepository employees,
            ILookupRepository lookups,
            ILocationService locationService,
            IPhotoService photoService,
            INotificationService notificationService,
            ILogger<EmployeeService> logger)
        {
            _employees = employees;
            _lookups = lookups;
            _locationService = locationService;
            _photoService = photoService;
            _notificationService = notificationService;
            _logger = logger;
        }


        public async Task<EmployeeListViewModel> GetListAsync(string? search, int? departmentId, int page, int pageSize)
        {
            if (!EmployeeListViewModel.AllowedPageSizes.Contains(pageSize))
            {
                pageSize = EmployeeListViewModel.AllowedPageSizes[0];
            }
            if (page < 1)
            {
                page = 1;
            }

            var (employees, totalCount) = await _employees.GetPagedAsync(search, departmentId, page, pageSize);

            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (page > totalPages && totalPages > 0)
            {
                page = totalPages;
                (employees, totalCount) = await _employees.GetPagedAsync(search, departmentId, page, pageSize);
            }

            return new EmployeeListViewModel
            {
                Employees = employees,
                Search = search,
                DepartmentId = departmentId,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Departments = await GetDepartmentItemsAsync()
            };
        }

        public Task<Employee?> GetDetailsAsync(int id) => _employees.GetDetailsAsync(id);

        public Task<string?> GetPhotoFileNameAsync(int id) => _employees.GetPhotoFileNameAsync(id);


        public async Task<EmployeeFormViewModel?> GetForEditAsync(int id)
        {
            var employee = await _employees.GetByIdAsync(id);
            if (employee == null)
            {
                return null;
            }

            var model = new EmployeeFormViewModel
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId,
                Pincode = employee.Pincode,
                CityId = employee.CityId,
                HasPhoto = employee.PhotoFileName != null,
                Experiences = employee.Experiences
                    .OrderBy(x => x.StartDate)
                    .Select(x => new ExperienceViewModel
                    {
                        Id = x.Id,
                        CompanyName = x.CompanyName,
                        Designation = x.Designation,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        JobDescription = x.JobDescription
                    })
                    .ToList()
            };

            await LoadFormDataAsync(model);
            return model;
        }

        public async Task LoadFormDataAsync(EmployeeFormViewModel model)
        {
            model.Departments = await GetDepartmentItemsAsync();

            model.CityOptions = await _locationService.GetCitiesByPincodeAsync(model.Pincode);

            var selectedCity = model.CityOptions.FirstOrDefault(c => c.CityId == model.CityId);
            model.StateName = selectedCity?.StateName;
            model.CountryName = selectedCity?.CountryName;

            if (model.Id > 0)
            {
                model.HasPhoto = await _employees.GetPhotoFileNameAsync(model.Id) != null;
            }
        }

        public async Task<bool> IsEmailAvailableAsync(string? email, int id)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true; // [Required] shows its own message
            }

            return !await _employees.EmailExistsAsync(email.Trim(), id);
        }


        public async Task<ServiceResult> CreateAsync(EmployeeFormViewModel model)
        {
            var check = await ValidateBusinessRulesAsync(model);
            if (!check.Succeeded)
            {
                return check;
            }

            string? photoFileName = null;
            if (model.Photo != null)
            {
                photoFileName = await _photoService.SaveAsync(model.Photo);
            }

            var employee = new Employee
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                DepartmentId = model.DepartmentId!.Value,
                Pincode = model.Pincode.Trim(),
                CityId = model.CityId!.Value,
                PhotoFileName = photoFileName,
                CreatedAt = DateTime.UtcNow,
                Experiences = model.Experiences.Select(ToEntity).ToList()
            };

            await _employees.AddAsync(employee);

            var saveResult = await TrySaveAsync();
            if (!saveResult.Succeeded)
            {
                _photoService.Delete(photoFileName); 
                return saveResult;
            }

            _logger.LogInformation("Employee {EmployeeId} created", employee.Id);

            await _notificationService.NotifyAsync(NotificationEventType.EmployeeCreated, employee.Id, employee.Name, employee.Email);

            return ServiceResult.Success();
        }


        public async Task<ServiceResult> UpdateAsync(EmployeeFormViewModel model)
        {
            var employee = await _employees.GetByIdAsync(model.Id);
            if (employee == null)
            {
                return ServiceResult.Fail(string.Empty, "Employee not found. It may have been deleted.");
            }

            var check = await ValidateBusinessRulesAsync(model);
            if (!check.Succeeded)
            {
                return check;
            }

            string? oldPhoto = employee.PhotoFileName;
            string? newPhoto = null;
            if (model.Photo != null)
            {
                newPhoto = await _photoService.SaveAsync(model.Photo);
                employee.PhotoFileName = newPhoto;
            }

            employee.Name = model.Name.Trim();
            employee.Email = model.Email.Trim();
            employee.DepartmentId = model.DepartmentId!.Value;
            employee.Pincode = model.Pincode.Trim();
            employee.CityId = model.CityId!.Value;
            employee.UpdatedAt = DateTime.UtcNow;

            SyncExperiences(employee, model.Experiences);

            var saveResult = await TrySaveAsync();
            if (!saveResult.Succeeded)
            {
                _photoService.Delete(newPhoto);
                return saveResult;
            }

            if (newPhoto != null)
            {
                _photoService.Delete(oldPhoto);
            }

            _logger.LogInformation("Employee {EmployeeId} updated", employee.Id);
            await _notificationService.NotifyAsync(NotificationEventType.EmployeeUpdated, employee.Id, employee.Name, employee.Email);

            return ServiceResult.Success();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _employees.GetByIdAsync(id);
            if (employee == null)
            {
                return false;
            }

            _employees.Remove(employee);
            await _employees.SaveChangesAsync();

            _photoService.Delete(employee.PhotoFileName);

            _logger.LogInformation("Employee {EmployeeId} deleted", id);
            await _notificationService.NotifyAsync(NotificationEventType.EmployeeDeleted, employee.Id, employee.Name, employee.Email);

            return true;
        }

        private async Task<ServiceResult> ValidateBusinessRulesAsync(EmployeeFormViewModel model)
        {
            if (!await IsEmailAvailableAsync(model.Email, model.Id))
            {
                return ServiceResult.Fail(nameof(model.Email), EmailTakenMessage);
            }

            if (!await _locationService.IsCityInPincodeAsync(model.CityId!.Value, model.Pincode))
            {
                return ServiceResult.Fail(nameof(model.CityId), "Selected city does not belong to the entered Pincode.");
            }

            if (model.Photo != null)
            {
                var photoError = _photoService.Validate(model.Photo);
                if (photoError != null)
                {
                    return ServiceResult.Fail(nameof(model.Photo), photoError);
                }
            }

            return ServiceResult.Success();
        }

        /// <summary>
        /// Makes the employee's experiences match what was posted:
        ///  - existing row not posted any more -> removed
        ///  - posted row with Id > 0           -> updated
        ///  - posted row with Id = 0           -> added
        /// </summary>
        private static void SyncExperiences(Employee employee, List<ExperienceViewModel> posted)
        {
            var postedIds = posted.Where(x => x.Id > 0).Select(x => x.Id).ToList();

            var removed = employee.Experiences.Where(x => !postedIds.Contains(x.Id)).ToList();
            foreach (var experience in removed)
            {
                employee.Experiences.Remove(experience);
            }

            foreach (var item in posted)
            {
                if (item.Id == 0)
                {
                    employee.Experiences.Add(ToEntity(item));
                    continue;
                }

                var existing = employee.Experiences.FirstOrDefault(x => x.Id == item.Id);
                if (existing == null)
                {
                    continue; 
                }

                existing.CompanyName = item.CompanyName.Trim();
                existing.Designation = item.Designation.Trim();
                existing.StartDate = item.StartDate!.Value.Date;
                existing.EndDate = item.EndDate!.Value.Date;
                existing.JobDescription = item.JobDescription?.Trim();
            }
        }

        private static EmployeeExperience ToEntity(ExperienceViewModel item)
        {
            return new EmployeeExperience
            {
                CompanyName = item.CompanyName.Trim(),
                Designation = item.Designation.Trim(),
                StartDate = item.StartDate!.Value.Date,
                EndDate = item.EndDate!.Value.Date,
                JobDescription = item.JobDescription?.Trim()
            };
        }

        private async Task<ServiceResult> TrySaveAsync()
        {
            try
            {
                await _employees.SaveChangesAsync();
                return ServiceResult.Success();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving employee");

                if (ex.InnerException?.Message.Contains("IX_Employees_Email") == true)
                {
                    return ServiceResult.Fail("Email", EmailTakenMessage);
                }

                return ServiceResult.Fail(string.Empty, "Could not save the employee because of a database error. Please try again.");
            }
        }

        private async Task<List<SelectListItem>> GetDepartmentItemsAsync()
        {
            var departments = await _lookups.GetDepartmentsAsync();
            return departments.Select(d => new SelectListItem(d.Name, d.Id.ToString())).ToList();
        }
    }
}
