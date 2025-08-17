using System.ComponentModel.DataAnnotations;

namespace Company.ViewModels.Department
{
    public class UpdateDepartmentViewModel
    {


        public int Id { get; set; }

        public required string Name { get; set; }
        

        public required string Code { get; set; }
        [Display(Name = "Creation Date")]
        public DateOnly CreationDate { get; set; }
        public string? Description { get; set; }

    }
}
