using Linkdev.Ikea.DAL.common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models.EmployeeDtos
{
    public record EmployeeUpdateDto(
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
  int? DepartmentId
  );
}
