using Linkdev.Ikea.BLL.models.EmployeeDetailsDto;
using Linkdev.Ikea.BLL.models.EmployeeDtos;
using Linkdev.Ikea.DAL.persistence.common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.services.EmployeeService
{
    public interface IEmployeeService
    {

        public Pagination<EmployeeDto> GetAllEmployees(QueryParams queryParams); //paginated w filter optional 
        public EmployeeDetailsDto? GetEmployeeDetails(int id);
        public EmployeeDto? GetEmployeeById(int id);

        public void UpdateEmployee(EmployeeUpdateDto employeeUpdateDto);
        public int CreateEmployee(EmployeeCreateDto employeeCreateDto);
        public void DeleteEmployee(int id);
    }
}
