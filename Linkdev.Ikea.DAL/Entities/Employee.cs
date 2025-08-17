using Linkdev.Ikea.DAL.common.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.Entities
{
    public class Employee:BaseAuditableEntity<int>
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Address { get; set; }
        public int? Age { get; set; }
        public string? Image { get; set; }
        public string? Email { get; set; }
        public decimal Salary { get; set; }

        public bool IsActive { get; set; }
        public  Gender gender { get; set; }
        public EmployeeType employeeType { get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly HireDate { get; set; }
        [ForeignKey(nameof(Department))]
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
    }
}
