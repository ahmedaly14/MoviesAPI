using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Infrastructure.Data;
using MoviesAPI.Infrastructure.Data.Interceptors;
using MoviesAPI.Infrastructure.Repositories;
using MoviesAPI.Infrastructure.Services;

namespace MoviesAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ── EF Core ───────────────────────────────────────────────────────
        // SQL Server is the real target. Setting Database:Provider=Sqlite (see
        // appsettings.Production.json) switches the demo deployment to a file-based
        // SQLite database, which is what makes the public demo free to host.
        var provider = configuration["Database:Provider"] ?? "SqlServer";
        var useSqlite = string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase);

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (useSqlite)
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseSqlServer(
                    connectionString,
                    sql => sql.EnableRetryOnFailure(maxRetryCount: 5).CommandTimeout(30));
            }

            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
#if DEBUG
            options.EnableSensitiveDataLogging().EnableDetailedErrors();
#endif
        });

        // ── Caching ───────────────────────────────────────────────────────
        services.AddMemoryCache();

        // ── Repositories ─────────────────────────────────────────────────
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<ITvShowRepository, TvShowRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // ── Unit of Work ─────────────────────────────────────────────────
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ── Services ──────────────────────────────────────────────────────
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ICacheService, CacheService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpContextAccessor();

        return services;
    }

    /// <summary>
    /// Creates the database schema when needed and seeds the demo catalog.
    /// Call this from Program.cs on startup.
    /// </summary>
    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
        => await DbSeeder.SeedAsync(services);
}
