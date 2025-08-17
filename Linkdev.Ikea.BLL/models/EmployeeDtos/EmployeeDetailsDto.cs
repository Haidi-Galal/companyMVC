using Linkdev.Ikea.BLL.models.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models.EmployeeDetailsDto
{
    public record EmployeeDetailsDto(DepartmentDto DepartmentDto, EmployeeDto EmployeeDto,
        int YearsOfExperience,string ManagerName , int ManagerId
)
    {
    }

}
