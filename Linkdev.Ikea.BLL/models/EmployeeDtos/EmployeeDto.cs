using Linkdev.Ikea.DAL.common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models.EmployeeDtos
{
    public record EmployeeDto(
    int id,
    string FirstName,
    string LastName,
    string? Address,
    int? Age,
    string? Image,
    string? Email,
    decimal Salary,
    bool IsActive,
    Gender gender,
    EmployeeType employeeType,
    string? PhoneNumber,
    DateOnly HireDate,
    int? DepartmentId,
     string CreatedBy ,
     string LastModifiedBy ,
     DateTime CreatedOn ,
     DateTime LastModifiedOn,
     string DepartmentName)
    {
        public string FullName => $"{FirstName} {LastName}";
        public string FormattedDate => HireDate.ToString("dd/MM/yyyy");
    }



}
