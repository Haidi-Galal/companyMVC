using Linkdev.Ikea.BLL.models;
using Linkdev.Ikea.BLL.models.EmployeeDetailsDto;
using Linkdev.Ikea.BLL.models.EmployeeDtos;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.services.EmployeeService
{
    public class EmployeeService : IEmployeeService

    {
        private readonly IUnitOfWork unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public int CreateEmployee(EmployeeCreateDto employeeCreateDto)
        {
            validateCreateEmployee(employeeCreateDto);
            unitOfWork.employeeRepoistory.Add(new Employee()
            {
                FirstName = employeeCreateDto.FirstName,
                LastName = employeeCreateDto.LastName,
                Address = employeeCreateDto.Address,
                Age = employeeCreateDto.Age,
                CreatedBy = "System", // Assuming system user for now
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                 Email=employeeCreateDto.Email,
                 IsActive = employeeCreateDto.IsActive,
                 gender=employeeCreateDto.gender,
                employeeType = employeeCreateDto.employeeType,
                PhoneNumber=employeeCreateDto.PhoneNumber,
                Salary=employeeCreateDto.Salary,
                LastModifiedBy = "System", // Assuming system user for now
                DepartmentId = employeeCreateDto.DepartmentId
                 



            }



            );
          return  unitOfWork.Complete();

        }

        private void validateCreateEmployee(EmployeeCreateDto employeeCreateDto)
        {
            if (employeeCreateDto.Salary < 5000)
                throw new  Exception("Salary must be greater than or equal to 5000.");
           var dept= unitOfWork.departmentRepoistory.Get(employeeCreateDto.DepartmentId);
            if (dept is null)
                throw new Exception($"There is no Department of id {employeeCreateDto.DepartmentId}");
            if( employeeCreateDto.Age < 18)
                throw new Exception("Employee age must be greater than or equal to 18.");

        }

        public void DeleteEmployee(int id)
        {
            unitOfWork.employeeRepoistory.Delete(id);
            unitOfWork.Complete();
        }

        public Pagination<EmployeeDto> GetAllEmployees(QueryParams queryParams)
        {
            
            Func<IQueryable<Employee>, IQueryable<Employee>> includes = q => q.Include(e => e.Department);

            queryParams.PageIndex = queryParams.PageIndex < 0 ? 1 : queryParams.PageIndex;
            queryParams.PageSize = queryParams.PageSize < 0 ? 2 : queryParams.PageSize;
          var returned=  unitOfWork.employeeRepoistory.GetAll(queryParams,null,
                false,
                 includes

                );

            var result = new Pagination<EmployeeDto>()
            {
                Data = returned.Data.Select(e => new EmployeeDto(
                    e.Id, e.FirstName, e.LastName
                    ,e.Address, e.Age, e.Image, e.Email, e.Salary, e.IsActive, e.gender,e.employeeType,
                    e.PhoneNumber, e.HireDate, e.DepartmentId, e.CreatedBy, e.LastModifiedBy,
                    e.CreatedOn, e.LastModifiedOn,e.Department!.Name

                    ))
                ,
                PageIndex=queryParams.PageIndex,
                TotalCount=returned.TotalCount,
                 PageSize=queryParams.PageSize





            };
            return result;







        }

        public EmployeeDto? GetEmployeeById(int id)
        {
          var e= unitOfWork.employeeRepoistory.Get(id);
            if (e is null)
                return null;
            return new EmployeeDto(e.Id, e.FirstName, e.LastName
                    , e.Address, e.Age, e.Image, e.Email, e.Salary, e.IsActive, e.gender, e.employeeType,
                    e.PhoneNumber, e.HireDate, e.DepartmentId, e.CreatedBy, e.LastModifiedBy,
                    e.CreatedOn, e.LastModifiedOn,e.Department!.Name);
        }

        public EmployeeDetailsDto? GetEmployeeDetails(int id)
        {
           var e= unitOfWork.employeeRepoistory.Get(e => e.Id.Equals(id),
                includes: q => q.Include(e=>e.Department).ThenInclude(D=>D!.Manager));
            if (e is null)
                return null;
           
            DepartmentDto departmentDto = new DepartmentDto(e.Department!.Id, e.Department.Name, e.Department.Code,e.Department.CreationDate);
            var managerName01 = e.Department?.Manager?.FirstName;
            var managerName02 = e.Department?.Manager?.LastName;



            int years = DateOnly.FromDateTime(DateTime.UtcNow).Year - e.HireDate.Year;
          return  new EmployeeDetailsDto(departmentDto, new EmployeeDto(e.Id, e.FirstName, e.LastName
 , e.Address, e.Age, e.Image, e.Email, e.Salary, e.IsActive, e.gender, e.employeeType,
 e.PhoneNumber, e.HireDate, e.DepartmentId, e.CreatedBy, e.LastModifiedBy,
 e.CreatedOn, e.LastModifiedOn,e.Department?.Name??""), years, managerName01+ managerName02,e.Department?.Manager?.Id??0);


        }

        public void UpdateEmployee(EmployeeUpdateDto employeeUpdateDto)
        {
           var employee= unitOfWork.employeeRepoistory.Get(employeeUpdateDto.id);
            if (employee is null)
                return;
            validateEmployeeUpdateDto(employeeUpdateDto, employee);
            
            unitOfWork.employeeRepoistory.Update(new Employee() { 
                FirstName= employeeUpdateDto.FirstName,
                Id= employeeUpdateDto.id,
                Email=employeeUpdateDto.Email,
                Salary=employeeUpdateDto.Salary,
                PhoneNumber=employeeUpdateDto.PhoneNumber,
                 LastName=employeeUpdateDto.LastName,
                 gender=employeeUpdateDto.gender,
                 Address=employeeUpdateDto.Address,
                 Age=employeeUpdateDto.Age,
                 Image=employeeUpdateDto.Image,
                 DepartmentId=employeeUpdateDto.DepartmentId,
                 employeeType=employeeUpdateDto.employeeType,
                 IsActive=employeeUpdateDto.IsActive
                 
            });
        }

        private void validateEmployeeUpdateDto(EmployeeUpdateDto employeeUpdateDto,Employee employee)
        {
            var salary =employee.Salary + employee.Salary*0.1m;
            if (employeeUpdateDto.Salary < salary)
                throw new Exception("salary must be greater than or equal to 10% of the current salary.");
            if (employeeUpdateDto.Age < 18)
                throw new Exception("Employee age must be greater than or equal to 18.");

        }
    }
}
