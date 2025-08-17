using Linkdev.Ikea.DAL.common.Entities;
using System.ComponentModel.DataAnnotations;

namespace Company.ViewModels.Employee
{
    public class EmployeeDetailsViewModel
    {
        //yearofservice
        //depid, name,code,managername,managerdeptid
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Address { get; set; }
        public int? Age { get; set; }
        //public string? Image { get; set; }
        public string? Email { get; set; }
        public decimal Salary { get; set; }
        [Display(Name ="is Active")]
        public bool IsActive { get; set; }
        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }
        [Display(Name = "Phone Number")]

        public string? PhoneNumber { get; set; }
        public DateOnly HireDate { get; set; }
        public int? DepartmentId { get; set; }
        public string CreatedBy { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastModifiedOn { get; set; }
        [Display(Name = "Department Name")]

        public string DepartmentName { get; set; }
        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";
        public string FormattedDate => HireDate.ToString("dd/MM/yyyy");
        [Display(Name ="years of experience")]
        public int YearsOfExperience { get; set; }
        public string ManagerName { get; set; }
        public int ManagerId { get; set; }
        [Display(Name = "Code of Department")]

        public string DepartmentCode { get; set; }
    }
}
