using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Company.ViewModels.Department
{
    public class CreateDepartmentViewModel
    {
       
        [Required(ErrorMessage = "Department name is required.")]

        public required string Name { get; set; }
        [Required(ErrorMessage = "Department Code is required.")]


        public required string Code { get; set; }
        [Display(Name = "Creation Date")]
        public DateOnly CreationDate { get; set; }
        public string? Description { get; set; }



    }
}
