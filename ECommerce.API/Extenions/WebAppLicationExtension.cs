using ECommerce.Domain.Contracts;

namespace ECommerce.API.Extenions
{
    public static class WebAppLicationExtension
    {
        public static async Task<WebApplication> SeedandmigrateDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("catalog");
            await seeder.SeedDataAsync();

            return app;
        }
    }
}
