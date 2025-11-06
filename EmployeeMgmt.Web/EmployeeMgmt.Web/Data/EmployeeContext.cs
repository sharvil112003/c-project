using EmployeeMgmt.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMgmt.Web.Data
{
    public class EmployeeContext:DbContext
    {

     public EmployeeContext(DbContextOptions<EmployeeContext> options) : base(options) { }
        
         
     public DbSet<Employee> Employees { get; set; }
     
    }
}
