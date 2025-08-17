using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.BLL.models
{
    public record DepartmentDto(int Id, string Name, string Code, DateOnly CreationDate);
}
