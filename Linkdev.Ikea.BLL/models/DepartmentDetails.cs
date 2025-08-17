using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models
{
    public record DepartmentDetails(int Id, string Name, string? Description, string Code, DateOnly CreationDate, string CreatedBy, string LastModifiedBy, DateTime CreatedOn, DateTime LastModifiedOn);
}
