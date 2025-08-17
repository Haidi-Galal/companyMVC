using Linkdev.Ikea.BLL.models;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;
        }

        public int AddDepartment(CreateDepartmentDto department)
        {
            var dept = new Department()
            {
                Code = department.Code,
                Name = department.Name,
                CreatedBy = "", // Assuming a default value for CreatedBy
                CreationDate = department.CreationDate,
                Description = department.Description ?? "", // Default to empty string if null
                LastModifiedBy = "" // Assuming a default value for LastModifiedBy
            };
             _unitOfWork.departmentRepoistory.Add(dept);
            return _unitOfWork.Complete();
        }

        public bool DeleteDepartment(int id)
        {
            _unitOfWork.departmentRepoistory.Delete(id);
           return  _unitOfWork.Complete() >0? true:false;
        }

        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
           var depts= _unitOfWork.departmentRepoistory.GetAll();
            foreach (var dept in depts)

                yield return new DepartmentDto(dept.Id,dept.Name, dept.Code, dept.CreationDate);
        }

        public DepartmentDetails? GetDepartmentById(int id)
        {

            var dept = _unitOfWork.departmentRepoistory.Get(id);
            if (dept is null)
                return null;

            return new DepartmentDetails(dept.Id, dept.Name, dept.Description, dept.Code, dept.CreationDate, dept.CreatedBy, dept.LastModifiedBy, dept.CreatedOn, dept.LastModifiedOn);
        }

        public int UpdateDepartment(UpdateDepartment department)
        {
            var dept = new Department()
            {
                Id = department.Id,
                Code = department.Code,
                Name = department.Name,
                Description = department.Description,
                CreationDate = department.CreationDate,

            };
            _unitOfWork.departmentRepoistory.Update(dept);
           return  _unitOfWork.Complete();
            

        }
    }
}
