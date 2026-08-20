using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EnterpriseHRsystem.Models;

namespace EnterpriseHRsystem.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeeController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .OrderBy(e => e.EmployeeName)
                .ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        // GET: Employee/Create -> ab email/userId prefill support karta hai
        [Authorize(Roles = "Admin,HRManager")]
        public IActionResult Create(string userId = null, string email = null)
        {
            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName");

            var employee = new Employee();
            if (!string.IsNullOrEmpty(email)) employee.Email = email;
            if (!string.IsNullOrEmpty(userId)) employee.UserId = userId;

            return View(employee);
        }

        // POST: Employee/Create -> auto-link agar userId nahi mila to email se try karega
        [Authorize(Roles = "Admin,HRManager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(employee.UserId))
                {
                    var matchingUser = await _userManager.FindByEmailAsync(employee.Email);
                    if (matchingUser != null)
                        employee.UserId = matchingUser.Id;
                }

                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Employee added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        [Authorize(Roles = "Admin,HRManager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Employee updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmployeeId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            ViewBag.DebugErrors = string.Join(" | ", errors);

            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        [Authorize(Roles = "Admin,HRManager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Employee deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id);
        }

        public async Task<IActionResult> Search(string searchTerm, int? departmentId)
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                employees = employees.Where(e =>
                    e.EmployeeName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm) ||
                    e.PhoneNumber.Contains(searchTerm));
            }

            if (departmentId.HasValue && departmentId > 0)
            {
                employees = employees.Where(e => e.DepartmentId == departmentId);
            }

            ViewBag.Departments = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName", departmentId);
            ViewBag.SearchTerm = searchTerm;

            var result = await employees.OrderBy(e => e.EmployeeName).ToListAsync();
            return View(result);
        }
    }
}