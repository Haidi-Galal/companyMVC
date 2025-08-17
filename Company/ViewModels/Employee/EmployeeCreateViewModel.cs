using Linkdev.Ikea.DAL.common.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Company.ViewModels.Employee
{
    public class EmployeeCreateViewModel
    {

        [Required(ErrorMessage ="first name is needed")]
        [Display(Name = "First Name")]

        public string FirstName { get; set; }
        [Required(ErrorMessage = "last name is needed")]
        [Display(Name ="Last Name")]
        public string LastName { get; set; }
        public string? Address { get; set; }
        [Range(18d,20d)]
        public int Age { get; set; }
        public string? Image { get; set; }
        [RegularExpression(pattern: "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")]
        public string? Email { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public Gender gender { get; set; }
        public EmployeeType employeeType { get; set; }
        public string? PhoneNumber { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public int depid { get; set; }
    }
}
