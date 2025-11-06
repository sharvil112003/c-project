using EmployeeMgmt.Web.Data;
using EmployeeMgmt.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeeMgmt.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeContext _context;
        public EmployeeController(EmployeeContext context)
        {
            _context = context;
        }
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            var employee = await _context.Employees.ToListAsync();
            return View(employee);
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("Name,Department,Email,Salary,JoiningDate")] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                // Return the form with validation messages
                return View(employee);
            }

            try
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex)
            {
                // Optional: log ex
                ModelState.AddModelError(string.Empty, "Unable to save changes. Please try again.");
                return View(employee);
            }
        }


        // GET: EmployeeController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var item = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            return View(item);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, [Bind("Id,Name,Department,Email,Salary,JoiningDate")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // GET: EmployeeController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var item = await _context.Employees.FirstOrDefaultAsync(x=>x.Id ==  id);
            return View(item);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null) { 
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
