// Repositories/EmployeeRepository.cs
using EmployeeMgmt.Web.Data;
using EmployeeMgmt.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMgmt.Web.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeContext _context;
        public EmployeeRepository(EmployeeContext context) => _context = context;

        public Task<List<Employee>> GetAllAsync() =>
            _context.Employees.AsNoTracking().ToListAsync();

        public Task<Employee?> GetByIdAsync(int id, bool asNoTracking = false)
        {
            var query = _context.Employees.AsQueryable();
            if (asNoTracking) query = query.AsNoTracking();
            return query.FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<bool> ExistsAsync(int id) =>
            _context.Employees.AnyAsync(e => e.Id == id);

        public async Task CreateAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            // Load tracked entity and copy fields to avoid accidental inserts
            var existing = await _context.Employees.FindAsync(employee.Id);
            if (existing is null) throw new KeyNotFoundException($"Employee {employee.Id} not found.");

            existing.Name = employee.Name;
            existing.Department = employee.Department;
            existing.Email = employee.Email;
            existing.Salary = employee.Salary;
            existing.JoiningDate = employee.JoiningDate;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing is null) return;

            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}
