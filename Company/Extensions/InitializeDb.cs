using Linkdev.Ikea.DAL.interfaces;

namespace Company.Extensions
{
    public static class InitializeDb
    {

        // This class is used to initialize the database and seed it with initial data.
        // It can be used in the startup configuration of the application.

        public static async void Initialize(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope() ;
            
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                dbInitializer.InitalizeDb();
             await  dbInitializer.Seed();
            
        }





    }
}
