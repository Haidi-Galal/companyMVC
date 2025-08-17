using Linkdev.Ikea.DAL.common.Entities;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.persistence.common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.interfaces
{
    public interface IGenericRepoistory<TEntity, Tkey>
        where TEntity : BaseEntity<Tkey>
        where Tkey :IEquatable<Tkey>

    {

        public IEnumerable<TEntity> GetAll(bool withNoTrack = false);
        public Pagination<TEntity> GetAll
            (QueryParams queryParams,
            Expression<Func<TEntity, bool>>? filter,
            
            bool withNoTrack = false,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null
            
            );


        public TEntity? Get(int id);

        public TEntity? Get
            (
           Expression< Func<TEntity, bool>> filter, 
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null
            );
        public void Add(TEntity entity);
        public void Update(TEntity entity);
        public void Delete(int id);
        public bool Exists(Expression<Func<TEntity, bool>> filter);



    }
}
