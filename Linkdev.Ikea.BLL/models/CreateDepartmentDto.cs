using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models
{
    public record CreateDepartmentDto(string Name, string? Description, string Code, DateOnly CreationDate);
}
