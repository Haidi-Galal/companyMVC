using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.repoistories
{
    public class EmployeeRepoistory : GenericRepoistory<Employee, int>,IEmployeeRepoistory
    {
        
        public EmployeeRepoistory(ApplicationDbContext context):base(context)
        {
            
        }
    }
}
