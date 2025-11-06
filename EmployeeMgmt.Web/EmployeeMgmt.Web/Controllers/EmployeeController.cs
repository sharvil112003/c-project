// Controllers/EmployeeController.cs
using EmployeeMgmt.Web.Models;
using EmployeeMgmt.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMgmt.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeController(IEmployeeRepository repo) => _repo = repo;

        // GET: /Employee
        public async Task<IActionResult> Index()
        {
            var employees = await _repo.GetAllAsync();
            return View(employees);
        }

        // GET: /Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var emp = await _repo.GetByIdAsync(id, asNoTracking: true);
            if (emp is null) return NotFound();
            return View(emp);
        }

        // GET: /Employee/Create
        public IActionResult Create() => View();

        // POST: /Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Department,Email,Salary,JoiningDate")] Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);

            try
            {
                await _repo.CreateAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. Please try again.");
                return View(employee);
            }
        }

        // GET: /Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _repo.GetByIdAsync(id, asNoTracking: true);
            if (emp is null) return NotFound();
            return View(emp);
        }

        // POST: /Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Department,Email,Salary,JoiningDate")] Employee employee)
        {
            if (id != employee.Id) return BadRequest();
            if (!ModelState.IsValid) return View(employee);

            try
            {
                await _repo.UpdateAsync(employee);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _repo.ExistsAsync(id)) return NotFound();
                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. Please try again.");
                return View(employee);
            }
        }

        // GET: /Employee/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _repo.GetByIdAsync(id, asNoTracking: true);
            if (emp is null) return NotFound();
            return View(emp);
        }

        // POST: /Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
