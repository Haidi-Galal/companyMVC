using Linkdev.Ikea.BLL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.services
{
    public interface  IDepartmentService
    {
        public IEnumerable<DepartmentDto> GetAllDepartments();
        public DepartmentDetails? GetDepartmentById(int id);
        public int AddDepartment(CreateDepartmentDto department);
        public int UpdateDepartment(UpdateDepartment department);
        public bool DeleteDepartment(int id);


    }
}
