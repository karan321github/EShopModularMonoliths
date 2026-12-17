using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data.Interceptors;

namespace Catalog
{
    // This class is used to register services and configure the Catalog module in the application.
    public static class CatalogModule
    {
        // This method is used to register services related to the Catalog module in the dependency injection container.
        public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Register services related to the Catalog module here
            // For example:
            // services.AddScoped<ICatalogService, CatalogService>();

            var connectionString = configuration.GetConnectionString("Database");
            services.AddDbContext<CatalogDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
                options.AddInterceptors(new AuditableEntityInterceptor());

            });
            services.AddScoped<IDataSeeder, CatalogDataSeeder>();

            return services;

        }
        // This method is used to configure the Catalog module middleware in the application pipeline.
        public static IApplicationBuilder UseCatalogModule(this IApplicationBuilder app)
        {
            // Configure the Catalog module middleware here

            //1. Use Api endpoint services.
            //2. Use application Use Case services.
            //3. User Data - Infrastructure services.
            app.UseMigration<CatalogDbContext>();
            return app;
        }
    }
}
