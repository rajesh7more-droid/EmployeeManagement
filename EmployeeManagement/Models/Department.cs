using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    public partial class Department
    {
        public int DeptId { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [Column("Department")] 
        public string? Name { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
