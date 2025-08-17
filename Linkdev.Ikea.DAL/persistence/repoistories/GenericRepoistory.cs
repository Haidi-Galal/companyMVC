using Linkdev.Ikea.DAL.common.Entities;
using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.common;
using Linkdev.Ikea.DAL.persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.repoistories
{
    public class GenericRepoistory<TEntity, Tkey> : IGenericRepoistory<TEntity, Tkey>
        where TEntity : BaseEntity<Tkey>
        where Tkey : IEquatable<Tkey>
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<TEntity> _dbSet;
        public GenericRepoistory(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
            _dbSet = _context.Set<TEntity>();

        }
        public void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void Delete(int id)
        {
           var entity= this.Get(id);
            if(entity is { })
                _dbSet.Remove(entity);

        }

        public IEnumerable<TEntity> GetAll (bool withNoTrack = false)
        {
            if (withNoTrack == false)
             return    _dbSet.AsNoTracking().ToList();

            return _dbSet.ToList();



        }

        public TEntity? Get(int id)
        {
          return  _dbSet.Find(id);
        }

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public Pagination<TEntity> GetAll(
             QueryParams queryParams,
            Expression<Func<TEntity, bool>>? filter=null,
            bool withNoTrack = false, Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null)
        {
            IQueryable<TEntity> query = _dbSet;
            if(withNoTrack ==false)
            {
                if (includes is { })
                    query = includes(query);
                if(filter is { })
                query = query.Where(filter);
                int count = query.Count();

                if (orderBy is { })
                    query = orderBy(query);


              query = query.Skip((queryParams.PageIndex - 1) * queryParams.PageSize)
                     .Take(queryParams.PageSize);

                return new Pagination<TEntity>() 
                { Data= query.AsNoTracking().ToList() ,
                TotalCount = count,
                PageIndex=queryParams.PageIndex,
                PageSize=queryParams.PageSize
                };


            }
            if (includes is { })
                query = includes(query);
            if (orderBy is { })
                query = orderBy(query);

              return new Pagination<TEntity>()
            {
                Data = query.AsNoTracking().ToList(),
                TotalCount = query.Count(),
                  PageIndex = queryParams.PageIndex,
                  PageSize = queryParams.PageSize
              };





        }

        public TEntity? Get(Expression<Func<TEntity, bool>> filter, Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null)
        {
            IQueryable<TEntity> query = _dbSet; //_dbset.Employees.Where().Includes()
          
           query=  query.Where(filter);
            if (includes is { })
            {
                query = includes(query);
            }

            return query.FirstOrDefault();


        }

        public bool Exists(Expression<Func<TEntity, bool>> filter)
        {
          return   _dbSet.Any(filter);
        }

       

       
    }
}
