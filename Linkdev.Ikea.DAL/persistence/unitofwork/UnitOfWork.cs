using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.Data;
using Linkdev.Ikea.DAL.persistence.repoistories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.unitofwork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly Lazy<IDepartmentRepoistory> _departmentRepoistory;
        private readonly Lazy<IEmployeeRepoistory> _employeeRepoistory;

        public IDepartmentRepoistory departmentRepoistory { get => _departmentRepoistory.Value; }

        public IEmployeeRepoistory employeeRepoistory => _employeeRepoistory.Value;

        public UnitOfWork(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            //departmentRepoistory = new DepartmentRepoistory(_applicationDbContext);
            _departmentRepoistory = new Lazy<IDepartmentRepoistory>(() => new DepartmentRepoistory(_applicationDbContext));
            _employeeRepoistory = new Lazy<IEmployeeRepoistory>(() => new EmployeeRepoistory(_applicationDbContext));
        }
        public int Complete()
        {
          return  _applicationDbContext.SaveChanges();
            
            
        }

        public void Dispose()
        {
            _applicationDbContext.Dispose();
        }
    }
}
