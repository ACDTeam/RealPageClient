using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Shane32.RealPageClient.Api;

internal static class AvailabilityApplication
{
    public static async Task<WebApplication> BuildAsync(WebApplicationBuilder builder)
    {
        builder.Services.AddCors();
        builder.Services.AddDbContextFactory<AvailabilityDatabase>((services, options) => {
            var configuration = services.GetRequiredService<IConfiguration>();
            var environment = services.GetRequiredService<IHostEnvironment>();
            var connectionString = new SqliteConnectionStringBuilder(configuration.GetConnectionString("AvailabilityCache")) {
                ForeignKeys = true,
            };
            if (string.IsNullOrEmpty(connectionString.DataSource))
                connectionString.DataSource = Path.Combine(environment.ContentRootPath, "availability.db");

            options.UseSqlite(connectionString.ToString());
        });
        builder.Services.AddRealPageClient(builder.Configuration.GetSection(RealPageClientOptions.ConfigurationSectionName));
        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.TryAddSingleton<IAvailableUnitsSource, AvailableUnitsSource>();
        builder.Services.AddSingleton<AvailabilityCache>();

        var app = builder.Build();
        var allowlist = app.Configuration.GetSection("AvailabilityApi").Get<AllowlistConfiguration>() ?? new();
        string[] allowedOrigins;
        await using (var scope = app.Services.CreateAsyncScope()) {
            var database = scope.ServiceProvider.GetRequiredService<AvailabilityDatabase>();
            await database.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
            allowedOrigins = await allowlist.SynchronizeAsync(database, app.Lifetime.ApplicationStopping);
        }

        var originSet = allowedOrigins.ToHashSet(StringComparer.Ordinal);
        app.Use(async (context, next) => {
            if (context.Request.Headers.TryGetValue("Origin", out var origins) &&
                (origins.Count != 1 || !originSet.Contains(origins[0]!))) {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            await next(context);
        });
        app.UseCors(policy => policy.WithOrigins(allowedOrigins).WithMethods(HttpMethods.Get));

        app.MapGet("/api/properties/{propertyId:int:min(1)}/units", async (
            int propertyId,
            AvailabilityCache cache,
            HttpContext context,
            CancellationToken cancellationToken) => {
                context.Response.Headers.CacheControl = "no-store";

                try {
                    var payload = await cache.GetAsync(propertyId, cancellationToken);
                    return payload == null ? Results.NotFound() : Results.Text(payload, "application/json");
                } catch (RealPageUnavailableException) {
                    return Results.Problem("RealPage availability is temporarily unavailable.", statusCode: StatusCodes.Status502BadGateway);
                }
            });

        return app;
    }
}
