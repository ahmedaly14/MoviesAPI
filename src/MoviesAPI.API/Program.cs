using Microsoft.EntityFrameworkCore;
using MoviesAPI.API.Extensions;
using MoviesAPI.API.Middleware;
using MoviesAPI.Application;
using MoviesAPI.Infrastructure;
using MoviesAPI.Infrastructure.Data;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

try
{
    Log.Information("Starting MoviesAPI...");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, cfg) =>
        cfg.ReadFrom.Configuration(ctx.Configuration)
           .ReadFrom.Services(services)
           .Enrich.FromLogContext()
           .Enrich.WithEnvironmentName()
           .Enrich.WithThreadId()
           .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
           .WriteTo.File("logs/moviesapi-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7));

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddControllers();
    builder.Services.AddRouting(opt => opt.LowercaseUrls = true);
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddAuthorizationPolicies();
    builder.Services.AddSwaggerWithJwt();
    builder.Services.AddApiCors(builder.Configuration);

    var app = builder.Build();

    // Creates the schema (migrations on SQL Server, model on SQLite) and seeds the
    // demo catalog. Safe to run on every start: it no-ops when data is already there.
    await app.Services.ApplyMigrationsAsync();

    app.UseMiddleware<ExceptionMiddleware>();

    // Swagger is on in Development and wherever Swagger:Enabled is set (the public
    // demo sets it in appsettings.Production.json).
    if (app.Configuration.GetValue("Swagger:Enabled", app.Environment.IsDevelopment()))
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "MoviesAPI v1");
            c.RoutePrefix = "swagger";
            c.DisplayRequestDuration();
        });
    }

    app.UseSerilogRequestLogging();

    // TLS is terminated by the host's proxy in production, so redirecting there
    // only adds a hop. Local development keeps the redirect.
    if (app.Environment.IsDevelopment())
        app.UseHttpsRedirection();

    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.UseCors("Default");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.MapGet("/health", async (AppDbContext db) =>
    {
        var connected = await db.Database.CanConnectAsync();
        return connected
            ? Results.Ok(new { status = "ok", database = "connected" })
            : Results.Json(new { status = "degraded", database = "unreachable" }, statusCode: 503);
    }).AllowAnonymous();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
