using Company.Extensions;
using Linkdev.Ikea.BLL;
using Linkdev.Ikea.DAL;
using Linkdev.Ikea.DAL.Entities;
using Linkdev.Ikea.DAL.persistence.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Company
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            #region Configure services & db context options 

            builder.Services.AddPersistence(builder.Configuration);
            builder.Services.AddBLLServices();

            //builder.Services.AddScoped<ApplicationDbContext>(service =>
            //{
            //    var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            //    optionsBuilder.UseSqlServer("Server=.;Database=IkeaDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            //    return new ApplicationDbContext(optionsBuilder.Options);

            //});


            //builder.Services.AddDbContext<ApplicationDbContext>(optionsAction => optionsAction.UseSqlServer("Server=.;Database=IkeaDb;Trusted_Connection=True;"),
            //  ServiceLifetime.Scoped, ServiceLifetime.Transient);

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                //options.Password.RequireLowercase = true;
                //options.Password.RequireUppercase = true;
                //options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            
                

            }).AddEntityFrameworkStores<ApplicationDbContext>();
            //builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme);
            //builder.Services.AddAuthentication(options =>
            //{
            //    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;

            //}
            //)
            //.AddCookie(action =>
            //{
            //    action.LoginPath = "/Auth/SignIn";
            //    action.LogoutPath = "/Auth/SignOut";
            //    action.AccessDeniedPath = "/Auth/AccessDenied";
            //    action.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Set the cookie expiration time




            //});
            builder.Services.ConfigureApplicationCookie(action =>
            {
                action.LoginPath = "/Auth/SignIn";
                action.LogoutPath = "/Auth/SignOut";
                action.AccessDeniedPath = "/Auth/AccessDenied";
                action.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Set the cookie expiration time

            });
            #endregion

            var app = builder.Build();
            app.Services.Initialize();
            
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
