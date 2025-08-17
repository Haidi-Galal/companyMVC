using Company.ViewModels.Employee;
using Linkdev.Ikea.BLL.services;
using Linkdev.Ikea.BLL.services.EmployeeService;
using Linkdev.Ikea.DAL.persistence.common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.Controllers
{
    [Authorize()]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly ILogger<EmployeeService> logger;
        private readonly IDepartmentService departmentService;

        public EmployeeController(IEmployeeService employeeService,ILogger<EmployeeService> logger,IDepartmentService departmentService)
        {
            this.employeeService = employeeService;
            this.logger = logger;
            this.departmentService = departmentService;
        }
        public IActionResult Index(int pageIndex = 1, int pageSize=3)
        {
         var employees=  employeeService.GetAllEmployees(new QueryParams
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            });

            var result = new PaginatedEmployeeViewModel()
            {
                Emoployees = employees.Data.Select(e => new EmployeeViewModel()
                {
                    Email = e.Email,
                    Address = e.Address,
                    Age = e.Age,
                    CreatedBy = e.CreatedBy,
                    CreatedOn = e.CreatedOn,
                    DepartmentName = e.DepartmentName,
                    EmployeeType = e.employeeType,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    IsActive = e.IsActive,
                    Salary = e.Salary,
                    PhoneNumber = e.PhoneNumber,
                    HireDate = e.HireDate,
                    Id = e.id,
                    DepartmentId = e.DepartmentId,
                    LastModifiedBy = e.LastModifiedBy,
                    Image = e.Image,
                    LastModifiedOn = e.LastModifiedOn,
                    Gender = e.gender,

                }
                )
              ,
               PageIndex = employees.PageIndex,
                PageSize = employees.PageSize,
                TotalCount = employees.TotalCount,
                




            };
            return View(result);
        }


        [HttpGet]
        public IActionResult GetEmployeeDetails(int? id)
        {
            if(!id.HasValue)
                return BadRequest("Employee ID is required.");
            var employeeDetails = employeeService.GetEmployeeDetails(id.Value);
            if (employeeDetails is null)
                return NotFound();

            var result = new EmployeeDetailsViewModel()
            {
                Address=employeeDetails.EmployeeDto.Address,
                Age=employeeDetails.EmployeeDto.Age,
                CreatedBy = employeeDetails.EmployeeDto.CreatedBy,
                CreatedOn = employeeDetails.EmployeeDto.CreatedOn,
                 Email=employeeDetails.EmployeeDto.Email,
                 FirstName=employeeDetails.EmployeeDto.FirstName,
                 LastName=employeeDetails.EmployeeDto.LastName,
                 PhoneNumber=employeeDetails.EmployeeDto.PhoneNumber,
                 Salary=employeeDetails.EmployeeDto.Salary,
                 EmployeeType=employeeDetails.EmployeeDto.employeeType,
                 Gender= employeeDetails.EmployeeDto.gender,
                 HireDate=employeeDetails.EmployeeDto.HireDate,
                 IsActive=employeeDetails.EmployeeDto.IsActive,
                 LastModifiedBy=employeeDetails.EmployeeDto.LastModifiedBy,
                 LastModifiedOn=employeeDetails.EmployeeDto.LastModifiedOn,
                 Id=employeeDetails.EmployeeDto.id,
                 YearsOfExperience=employeeDetails.YearsOfExperience,
                 ManagerName=employeeDetails.ManagerName,
                 ManagerId = employeeDetails.ManagerId,
                 DepartmentCode = employeeDetails.DepartmentDto.Code,
                DepartmentId = employeeDetails.DepartmentDto.Id,
                DepartmentName=employeeDetails.DepartmentDto.Name,
                





            };
            return View(result);

        }
        [HttpGet]
        public IActionResult Create()
        {
           var result= departmentService.GetAllDepartments();
            EmployeeCreateViewModel employeeCreateViewModel = new EmployeeCreateViewModel()
            {  
                Departments = result.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(d.Name, d.Id.ToString(), true))
            };
            return View(employeeCreateViewModel);
        }

    }
}
