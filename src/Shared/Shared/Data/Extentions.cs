
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Data
{
    public static class Extentions
    {
        // This method is used to migrate the database for a specific DbContext type.
        public static IApplicationBuilder UseMigration<TContext>(this IApplicationBuilder app) 
            where TContext : DbContext
        {
            
           MigrateDataBaseAsync<TContext>(app.ApplicationServices).GetAwaiter().GetResult();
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
    }
}

    
