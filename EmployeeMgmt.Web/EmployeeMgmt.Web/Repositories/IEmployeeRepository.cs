// Repositories/IEmployeeRepository.cs
using EmployeeMgmt.Web.Models;

namespace EmployeeMgmt.Web.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id, bool asNoTracking = false);
        Task<bool> ExistsAsync(int id);

        Task CreateAsync(Employee employee);              // Saves internally
        Task UpdateAsync(Employee employee);              // Saves internally
        Task DeleteAsync(int id);                         // Saves internally
    }
}
