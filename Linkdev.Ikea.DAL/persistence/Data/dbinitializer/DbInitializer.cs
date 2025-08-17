using Linkdev.Ikea.DAL.common;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.Data.dbinitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public DbInitializer(ApplicationDbContext dbContext,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }
        public void InitalizeDb()
        {
            if(_dbContext.Database.GetPendingMigrations().Any())
            {
                _dbContext.Database.Migrate();
            }
        }

        public async Task Seed()
        {
            if(!_dbContext.Departments.Any())
            {
              string data= System.IO.File.ReadAllText("../Linkdev.Ikea.DAL/persistence/Data/seeds/departments.json");

                var departments = System.Text.Json.JsonSerializer.Deserialize<List<Department>>(data);
                if(departments?.Count>0)
                {

                    _dbContext.Departments.AddRange(departments);
                    _dbContext.SaveChanges();


                }
            }
            if (!_dbContext.Employees.Any())
            {
                string data = System.IO.File.ReadAllText("../Linkdev.Ikea.DAL/persistence/Data/seeds/employees.json");

                var employees = System.Text.Json.JsonSerializer.Deserialize<List<Employee>>(data,
                    new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true,

                        Converters = { new EmployeeTypeConverter(), new GenderConverter() }
                    }
                    );
                if (employees?.Count > 0)
                {

                    Console.WriteLine(
                        employees[0].gender);
                    _dbContext.Employees.AddRange(employees);
                    _dbContext.SaveChanges();


                }
            }
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                var role = new IdentityRole()
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                };
                await roleManager.CreateAsync(role);

            }
            if (!userManager.Users.Any())
            {

                var user = new ApplicationUser()
                {
                    FirstName = "admin01",
                    LastName = "user",
                    Email = "admin01.user@gmail.com",
                    UserName = "admin01.user"
                };
                var result = await userManager.CreateAsync(user, "Admin@123");
                await userManager.AddToRoleAsync(user, "Admin");
            }

        }
    }
}
