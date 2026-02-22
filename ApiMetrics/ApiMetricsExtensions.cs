using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Prometheus;
using System.Text.Json;

namespace ApiCore.Metrics;

public static class ApiMetricsExtensions
{
    public static IApplicationBuilder UseApiMetrics(this IApplicationBuilder app, ApiMetricsConfig cfg)
    {
        var basePath = cfg.BasePath.TrimEnd('/');

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapGet(basePath + "/", async ctx =>
            {
                await ctx.Response.WriteAsJsonAsync(new
                {
                    ok = true,
                    service = cfg.ServiceName,
                    routes = new[]
                    {
                        basePath + "/metrics",
                        basePath + "/health",
                        basePath + "/buildinfo",
                        basePath + "/db"
                    }
                });
            });

            endpoints.MapGet(basePath + "/metrics", async ctx =>
            {
                ctx.Response.ContentType = "text/plain";
                await Metrics.DefaultRegistry.CollectAndExportAsTextAsync(ctx.Response.Body);
            });

            endpoints.MapGet(basePath + "/health", async ctx =>
            {
                await ctx.Response.WriteAsJsonAsync(new { ok = true });
            });

            endpoints.MapGet(basePath + "/buildinfo", async ctx =>
            {
                await ctx.Response.WriteAsJsonAsync(new
                {
                    ok = true,
                    service = cfg.ServiceName,
                    version = cfg.Version,
                    commit = cfg.Commit,
                    build_time = cfg.BuildTime,
                    timestamp = DateTime.UtcNow
                });
            });

            endpoints.MapPost(basePath + "/db", async ctx =>
            {
                cfg.Queryable = cfg.Queryable || !cfg.Queryable;
                using var reader = new StreamReader(ctx.Request.Body);
                var body = (await reader.ReadToEndAsync()).Trim();

                if (string.IsNullOrWhiteSpace(body))
                {
                    await ctx.Response.WriteAsJsonAsync(new { ok = true });
                    return;
                }

                if (!cfg.Queryable)
                {
                    ctx.Response.StatusCode = 404;
                    await ctx.Response.WriteAsJsonAsync(new { ok = false });
                    return;
                }

                var stripped = SqlGuard.StripAemPrefix(body);
                if (stripped == null || SqlGuard.IsMutatingOrDangerous(stripped))
                {
                    ctx.Response.StatusCode = 404;
                    await ctx.Response.WriteAsJsonAsync(new { ok = false });
                    return;
                }

                // Stub: actual DB execution intentionally left to consuming app
                await ctx.Response.WriteAsJsonAsync(new
                {
                    ok = true,
                    target = "stub",
                    query = stripped,
                    message = "DB execution must be implemented in consuming service"
                });
            });
        });

        return app;
    }

    public static IServiceCollection AddApiMetrics(this IServiceCollection services)
    {
        services.AddRouting();
        services.AddEndpointsApiExplorer();
        return services;
    }
}
