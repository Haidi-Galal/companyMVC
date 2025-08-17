using Linkdev.Ikea.DAL.common.Entities;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.persistence.Data.configurations.common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.Data.configurations
{
    internal class DepartmentConfigurations : BaseAuidtableConfigurations<Department,int>
    {

        public override void Configure(EntityTypeBuilder<Department> builder)
        {
            base.Configure(builder);
            builder.Property(D => D.Name)
               .HasColumnType("varchar(100)");
            builder.Property(D => D.Code)
               .HasColumnType("varchar(100)");
            builder.Property(D => D.Description)
                .HasColumnType("varchar(500)")
                .IsRequired(false);

        }
    }
}
