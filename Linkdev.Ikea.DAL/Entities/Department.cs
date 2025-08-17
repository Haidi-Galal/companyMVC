using Linkdev.Ikea.DAL.common.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.Entities
{
    public class Department :BaseAuditableEntity<int>
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public  string Code { get; set; } = "";
        public DateOnly CreationDate { get; set; }
        [InverseProperty(nameof(Employee.Department))]
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();

        [ForeignKey(nameof(Manager) )]
        public int? ManagerId { get; set; }
        public virtual Employee? Manager { get; set; } = null!;

    }
}
