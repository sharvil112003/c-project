using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeMgmt.Web.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        [Required]
        public string Department { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Range(10000, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
        public DateTime JoiningDate { get; set; }
    }

}
