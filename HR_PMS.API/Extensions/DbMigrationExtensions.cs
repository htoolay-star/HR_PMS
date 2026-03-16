using HR_PMS.Domain.Data.Seeder;
using HR_PMS.Shared.Constants;

namespace HR_PMS.API.Extensions
{
    public static class DbMigrationExtensions
    {
        public static async Task SeedDatabaseAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                var seeder = services.GetRequiredService<IDbSeeder>();
                await seeder.SeedAsync();
                Console.WriteLine(AuthMessages.System.SeedingSuccess);
            }
            catch (Exception ex)
            {
                Console.WriteLine(string.Format(AuthMessages.System.DatabaseSeedingError, ex.Message));
            }
        }
    }
}
