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
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.EnableRetryOnFailure(maxRetryCount: 5).CommandTimeout(30));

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
    /// Applies EF Core migrations then seeds initial data via DbSeeder.
    /// Call this from Program.cs on startup (dev/staging only).
    /// </summary>
    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
        => await DbSeeder.SeedAsync(services);
}
