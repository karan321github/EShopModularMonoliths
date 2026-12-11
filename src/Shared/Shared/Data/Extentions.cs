
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data.Seed;

namespace Shared.Data
{
    public static class Extentions
    {
        // This method is used to migrate the database for a specific DbContext type.
        public static IApplicationBuilder UseMigration<TContext>(this IApplicationBuilder app) 
            where TContext : DbContext
        {
            
           MigrateDataBaseAsync<TContext>(app.ApplicationServices).GetAwaiter().GetResult();
            // This method is used to seed the database for a specific DbContext type before starting the application.
           SeedDataAsync(app.ApplicationServices).GetAwaiter().GetResult();
           return app;
        }
        // This method is used to migrate the database for a specific DbContext type.
        private static async Task MigrateDataBaseAsync<TContext>(IServiceProvider serviceProvider)
            where TContext : DbContext
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TContext>();
            await dbContext.Database.MigrateAsync();
        }

        // This method is used to seed the database for a specific DbContext type before starting the application.
        private static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var seeders = scope.ServiceProvider.GetServices<IDataSeeder>();
            foreach (var seeder in seeders)
            {
                await seeder.SeedAllAsync();
            }
        }
    }
}

    
