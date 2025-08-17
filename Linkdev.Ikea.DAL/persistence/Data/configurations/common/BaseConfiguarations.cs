using Linkdev.Ikea.DAL.common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.Data.configurations.common
{
    internal class BaseConfiguarations<TEntity, Tkey> : IEntityTypeConfiguration<TEntity> where TEntity :
     BaseEntity<Tkey>
     where Tkey : IEquatable<Tkey>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property(D => D.Id).UseIdentityColumn(10, 10);


        }
    }
}
