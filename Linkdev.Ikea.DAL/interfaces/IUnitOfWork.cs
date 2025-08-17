using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.interfaces
{
    public interface IUnitOfWork
    {
        public IDepartmentRepoistory departmentRepoistory { get;  }
        public IEmployeeRepoistory employeeRepoistory { get; }


        int Complete();    
        void Dispose();
    }
}
