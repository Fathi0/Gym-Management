using Gym_Management.Contexts;
using Gym_Management.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrationAndSeddDate(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            if((await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeedig.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
