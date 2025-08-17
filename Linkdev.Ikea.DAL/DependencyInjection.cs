using Linkdev.Ikea.DAL.interfaces;
using Linkdev.Ikea.DAL.persistence.Data;
using Linkdev.Ikea.DAL.persistence.Data.dbinitializer;
using Linkdev.Ikea.DAL.persistence.unitofwork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection service,IConfiguration configuration)
        {
            

            //service.AddScoped<ApplicationDbContext>(service =>
            //{
            //    var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            //    optionsBuilder.UseSqlServer("Server=.;Database=IkeaDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            //    return new ApplicationDbContext(optionsBuilder.Options);

            //});

            service.AddDbContext<ApplicationDbContext>(optionsAction => optionsAction.UseLazyLoadingProxies().
            UseSqlServer(configuration.GetConnectionString("DefaultConnection")),
              ServiceLifetime.Scoped, ServiceLifetime.Transient);

            service.AddScoped<IDbInitializer, DbInitializer>();
            service.AddScoped<IUnitOfWork, UnitOfWork>();
            return service;

        }
    }
}
