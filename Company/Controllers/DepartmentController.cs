using Company.ViewModels.Department;
using Linkdev.Ikea.BLL.models;
using Linkdev.Ikea.BLL.services;
using Linkdev.Ikea.DAL.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.Controllers
{
    [Authorize(Roles ="Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<IDepartmentService> _logger;

        public DepartmentController(IDepartmentService departmentService, ILogger<IDepartmentService> logger)
        {
            _departmentService = departmentService;
            this._logger = logger;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments();

            return View(departments.Select(d => new DepartmentViewModel() { Code = d.Code, Name = d.Name, CreationDate = d.CreationDate, Id = d.Id }));
        }


        [HttpGet()]
        [ActionName("details")]
        public IActionResult GetDepartmentDetails(int? id)
        {
            if (id is null)
            {

                return BadRequest();
            }

            var department = _departmentService.GetDepartmentById(id.Value);
            if (department is null)
            {
                return NotFound();
            }

            return View(new DepartmentDetailsViewModel()
            {
                Code = department.Code,
                CreationDate = department.CreationDate,
                Description = department.Description,
                Id = department.Id,
                Name = department.Name,
                CreatedBy = department.CreatedBy,
                LastModifiedBy = department.LastModifiedBy,
                CreatedOn = department.CreatedOn,
                LastModifiedOn = department.LastModifiedOn





            }


                );


        }
        [ActionName("create")]
        [HttpGet]
        public IActionResult CreateDepartment()
        {
            return View("CreateDepartment");
        }


        [ActionName("create")]
        [HttpPost]
        public IActionResult CreateDepartment(CreateDepartmentViewModel model)
        {
            string Message = "Department Created Successfully";
            if (!ModelState.IsValid)
            {
                return View("CreateDepartment");

            }


            var department = new CreateDepartmentDto(model.Name,

                model.Description,
                model.Code,
                model.CreationDate);

            try
            {
                var result = _departmentService.AddDepartment(department) > 0 ? true : false;
                if (result == false)
                {
                    Message = "Failed in creation Department, please try again later";
                    TempData["Message"] = Message;
                    return View("CreateDepartment", model);
                }





            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex.StackTrace?.ToString());
                Message = "An error occurred while creating the department. Please try again later.";
                TempData["Message"] = Message;
                return View("CreateDepartment", model);
            }

            TempData["Message"] = Message;
            return RedirectToAction("Index", "Department");





        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);
            if (department is null)
            {
                return NotFound();
            }
            return View(new UpdateDepartmentViewModel()
            {
                CreationDate = department.CreationDate,
                Description = department.Description,
                Code = department.Code,
                Name = department.Name,
                Id = department.Id





            });

        }
        [HttpPost]

        public IActionResult Edit([FromRoute] int id, UpdateDepartmentViewModel model)
        {


            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var department = new UpdateDepartment(id, model.Name, model.Description, model.Code, model.CreationDate);
            string Message = "Department Updated Successfully";
            try
            {
                var result = _departmentService.UpdateDepartment(department) > 0 ? true : false;
                if (result == false)
                {
                    Message = "Failed in updating Department, please try again later";
                    TempData["Message"] = Message;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex.StackTrace?.ToString());
                Message = "An error occurred while updating the department. Please try again later.";
                TempData["Message"] = Message;
                return View(model);
            }

            TempData["Message"] = Message;
            return RedirectToAction("Index", "Department");


        }


        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteDepartment(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            string Message = "Department Deleted Successfully";
            try
            {
                var result = _departmentService.DeleteDepartment(id.Value);
                if (result == false)
                {
                    Message = "Failed in deleting Department, please try again later";
                    TempData["Message"] = Message;
                    return RedirectToAction("Index", "Department");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex.StackTrace?.ToString());
                Message = "An error occurred while deleting the department. Please try again later.";
                TempData["Message"] = Message;
                return RedirectToAction("Index", "Department");
            }
            TempData["Message"] = Message;
            return RedirectToAction("Index");
        }
    }
}
