using Clinc_Api.Contexts;
using Clinc_Api.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Clinc_Api.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<ClinicDbContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} pending migrations: {string.Join(", ", pendingMigrations)}", pendingMigrations.Count, string.Join(", ", pendingMigrations));
                await dbContext.Database.MigrateAsync(); 
            }
            var contentRootPath = app.Environment.ContentRootPath;
            var filesPath = Path.Combine(contentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger);
        }
    }
}
