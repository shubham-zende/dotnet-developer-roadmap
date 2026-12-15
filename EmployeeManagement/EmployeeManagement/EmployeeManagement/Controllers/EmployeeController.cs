using EmployeeManagement.Services;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IPhotoService _photoService;

        public EmployeeController(IEmployeeService employeeService, IPhotoService photoService)
        {
            _employeeService = employeeService;
            _photoService = photoService;
        }

        public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1, int pageSize = 10)
        {
            var model = await _employeeService.GetListAsync(search, departmentId, page, pageSize);
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetDetailsAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public async Task<IActionResult> Create()
        {
            var model = new EmployeeFormViewModel();
            await _employeeService.LoadFormDataAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _employeeService.CreateAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Employee added successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(result.ErrorField, result.ErrorMessage);
            }

            await _employeeService.LoadFormDataAsync(model);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _employeeService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var result = await _employeeService.UpdateAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Employee updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(result.ErrorField, result.ErrorMessage);
            }

            await _employeeService.LoadFormDataAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            bool deleted = await _employeeService.DeleteAsync(id);
            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Employee deleted successfully."
                : "Employee not found. It may already have been deleted.";

            
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(NoStore = true)]
        public async Task<IActionResult> Photo(int id)
        {
            var fileName = await _employeeService.GetPhotoFileNameAsync(id);
            var fullPath = fileName == null ? null : _photoService.GetFullPath(fileName);

            if (fullPath == null)
            {
                return File("~/images/no-photo.svg", "image/svg+xml");
            }

            return PhysicalFile(fullPath, _photoService.GetContentType(fileName!));
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> IsEmailAvailable(string? email, int id)
        {
            return Json(await _employeeService.IsEmailAvailableAsync(email, id));
        }
    }
}
