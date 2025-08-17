using Linkdev.Ikea.DAL.common.Entities;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.persistence.Data.configurations.common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.Data.configurations
{
    internal class EmployeeConfigrations: BaseAuidtableConfigurations<Employee,int>
    {

        public override void Configure(EntityTypeBuilder<Employee> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.FirstName)
                .HasMaxLength(50);
            builder.Property(e => e.LastName)
                .HasMaxLength(50);
            builder.Property(e => e.Address)
                .HasMaxLength(100);
            builder.Property(e => e.Email)
               .HasMaxLength(100);
            builder.Property(e => e.Salary)
              .HasPrecision(18, 2); // Assuming a precision of 18 and scale of 2 for salary

            builder.Property(e => e.employeeType)
                .HasConversion((employeetype) => employeetype.ToString(),
                               (value) => Enum.Parse<EmployeeType>(value));

            builder.Property(e => e.gender)
                .HasConversion((gender) => gender.ToString(),
                               (value) => Enum.Parse<Gender>(value));


        }

    }
}
