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
    internal class BaseAuidtableConfigurations<TEntity, Tkey> : BaseConfiguarations<TEntity,Tkey>
        where TEntity : BaseAuditableEntity<Tkey>
        where Tkey : IEquatable<Tkey>
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);
            builder.Property(D => D.CreatedOn)
           .HasDefaultValueSql("GetUtcDate()");
            builder.Property(D => D.LastModifiedOn)
                .HasComputedColumnSql("GetUtcDate()");
            builder.Property(D => D.CreatedBy)
                .HasColumnType("varchar(50)");
            builder.Property(D => D.LastModifiedBy)
                .HasColumnType("varchar(50)");

        }
    }
}
