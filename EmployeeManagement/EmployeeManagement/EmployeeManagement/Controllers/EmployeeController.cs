using EmployeeManagement.Data;
using EmployeeManagement.Models.Entities;
using EmployeeManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    // NOTE (Phase 1): still talks to the DbContext directly. Phase 2 moves this
    // logic into EmployeeService/EmployeeRepository so the controller stays thin.
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;

        public EmployeeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _db.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.City).ThenInclude(c => c.State)
                .OrderByDescending(e => e.Id)
                .ToListAsync();

            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _db.Employees
                .AsNoTracking()
                .Include(e => e.Department)
                .Include(e => e.City).ThenInclude(c => c.State).ThenInclude(s => s.Country)
                .Include(e => e.Experiences)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public async Task<IActionResult> Create()
        {
            var model = new EmployeeFormViewModel();
            await LoadDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeFormViewModel model)
        {
            await ValidateEmailIsUniqueAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            var employee = new Employee
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                DepartmentId = model.DepartmentId!.Value,
                Pincode = model.Pincode,
                CityId = model.CityId!.Value,
                CreatedAt = DateTime.UtcNow
            };

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Employee added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var model = new EmployeeFormViewModel
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId,
                Pincode = employee.Pincode,
                CityId = employee.CityId
            };
            await LoadDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            await ValidateEmailIsUniqueAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);
                return View(model);
            }

            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            // Copy only editable fields so CreatedAt / PhotoFileName are never overwritten.
            employee.Name = model.Name.Trim();
            employee.Email = model.Email.Trim();
            employee.DepartmentId = model.DepartmentId!.Value;
            employee.Pincode = model.Pincode;
            employee.CityId = model.CityId!.Value;
            employee.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // TODO (Phase 6): make Delete a POST with confirmation and anti-forgery token.
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee != null)
            {
                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Employee deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateEmailIsUniqueAsync(EmployeeFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                return;
            }

            var email = model.Email.Trim();
            var taken = await _db.Employees.AnyAsync(e => e.Email == email && e.Id != model.Id);
            if (taken)
            {
                ModelState.AddModelError(nameof(model.Email), "This Email Address is already registered.");
            }
        }

        private async Task LoadDropdownsAsync(EmployeeFormViewModel model)
        {
            model.Departments = await _db.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem(d.Name, d.Id.ToString()))
                .ToListAsync();

            // Temporary: lists every city. Phase 3 replaces this with the Pincode → City cascade.
            model.Cities = await _db.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem(c.Name + " (" + c.State.Name + ")", c.Id.ToString()))
                .ToListAsync();
        }
    }
}
