using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope   = services.CreateScope();
        var db       = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var password = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var logger   = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync(u => u.Username == "admin"))
        {
            db.Users.Add(new User
            {
                Username        = "admin",
                Email           = "admin@moviesapi.com",
                PasswordHash    = password.Hash("Admin@123"),
                FullName        = "System Admin",
                Role            = UserRole.Admin,
                IsEmailVerified = true,
                CreatedAt       = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
            logger.LogInformation("Seeded admin user");
        }

        if (!await db.Users.AnyAsync(u => u.Username == "johndoe"))
        {
            db.Users.Add(new User
            {
                Username        = "johndoe",
                Email           = "john@example.com",
                PasswordHash    = password.Hash("User@123"),
                FullName        = "John Doe",
                Role            = UserRole.User,
                IsEmailVerified = true,
                CreatedAt       = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
            logger.LogInformation("Seeded regular user");
        }

        await db.SaveChangesAsync();
    }
}
