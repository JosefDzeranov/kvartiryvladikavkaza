using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Domain.Entities;
using KVK.Api.Domain.Enums;

namespace KVK.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");

        const int maxAttempts = 12;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await db.Database.MigrateAsync();
                break;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger.LogWarning(ex, "Database migration attempt {Attempt}/{MaxAttempts} failed. Retrying...", attempt, maxAttempts);
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }

        if (!await db.Users.AnyAsync())
        {
            var hasher = new PasswordHasher<UserAccount>();
            var admin = new UserAccount
            {
                Email = "admin@kvk.local",
                FullName = "Administrator",
                Role = UserRole.Admin,
                IsActive = true
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
