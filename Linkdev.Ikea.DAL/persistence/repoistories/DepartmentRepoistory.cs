using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.repoistories
{
    public class DepartmentRepoistory :GenericRepoistory<Department,int>, IDepartmentRepoistory
    {

        public DepartmentRepoistory(ApplicationDbContext context) :base(context)
        {
            
        }
        //private readonly ApplicationDbContext _applicationDbContext;
        //public DepartmentRepoistory(ApplicationDbContext applicationDbContext)
        //{
        //    _applicationDbContext = applicationDbContext;
        //}
        //public void AddDepartment(Department department)
        //{
        //    _applicationDbContext.Add(department);
        //    //return _applicationDbContext.SaveChanges();

        //}

        //public void DeleteDepartment(int id)
        //{
        //    var dept=_applicationDbContext.Find<Department>(id);
        //    if(dept is not null)
        //    {
        //        _applicationDbContext.Departments.Remove(dept);
        //        //return _applicationDbContext.SaveChanges();
        //    }
        //    //return 0;

        //}

        //public IEnumerable<Department> GetAll(bool withNoTrack = false)
        //{
        //   if(withNoTrack==false)
        //    {
        //        return _applicationDbContext.Departments.AsNoTracking();
        //    }
        //    return _applicationDbContext.Departments;
        //}

        //public Department? GetById(int id)
        //{
        //  return _applicationDbContext.Find<Department>(id);

        //}

        //public void UpdateDepartment(Department department)
        //{
        //    _applicationDbContext.Update(department);
        //    //return _applicationDbContext.SaveChanges();
        //}
    }
}
